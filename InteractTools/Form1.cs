using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Spreadsheet;
using InteractTools.Commons;
using InteractTools.Models;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Timer = System.Windows.Forms.Timer;

namespace InteractTools
{
    public partial class Form1 : Form
    {
        int maxPage = 50;
        int maxProduct = 100;
        int maxThread = 4;
        List<MInput> inputs;
        private DateTime _nextTriggerTime;
        private Timer _timer;
        private bool isRunning=false;
        private static ConcurrentQueue<int> _jobQueue;
        private static SemaphoreSlim _semaphore;
        private MSet mSet;

        public Form1()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {            
            GenerateDefaultSetting();          

            _timer = new Timer();
            _timer.Interval = 1000 * 1; // kiểm tra mỗi 1 giây
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {           
            DateTime now = DateTime.Now;

            if (now >= _nextTriggerTime)
            {
                _ = StartTask();
                lblRunPrvStt.Text = $"Lần chạy gần nhất: {_nextTriggerTime.Hour}:{_nextTriggerTime.Minute} - {_nextTriggerTime.Day}.{_nextTriggerTime.Month}.{_nextTriggerTime.Year}";

                // Lên lịch lại cho ngày mai
                _nextTriggerTime = _nextTriggerTime.AddDays(1);
                lblRunNextStt.Text = $"Lần chạy tiếp theo: {_nextTriggerTime.Hour}:{_nextTriggerTime.Minute} - {_nextTriggerTime.Day}.{_nextTriggerTime.Month}.{_nextTriggerTime.Year}";
            }
        }

        private async Task StartTask()
        {           

            //Get selected profile
            List<MInput> runData = inputs.Where(x => x.IsSelected == true).ToList();

            foreach (MInput input in runData)
            {
                //Random keyword          
                Random rnd = new Random();
                var shuffled = input.ListKeywords.OrderBy(x => rnd.Next()).ToList();
                var randomItems = shuffled.Take(mSet.KeywordCount).ToList();
                input.SelectedKeywords = randomItems;                
            }         

            int parallelWorkers = Convert.ToInt16(mSet.ThreadCount);
            var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (s, e) => { e.Cancel = true; cts.Cancel(); };

            await RunWithQueueAsync(runData, parallelWorkers, cts.Token);
            Console.WriteLine("\nHoàn tất!");
        }

        private async Task RunWithQueueAsync(List<MInput> items,int parallelWorkers,CancellationToken ct)
        {
            if (parallelWorkers <= 0) parallelWorkers = Environment.ProcessorCount;

            // Queue
            var queue = new BlockingCollection<MInput>(new ConcurrentQueue<MInput>());

            // Push item into queue
            foreach (var it in items)
                queue.Add(it, ct);
            queue.CompleteAdding();

            // Create worker
            var workers = new List<Task>(parallelWorkers);
            for (int i = 0; i < parallelWorkers; i++)
            {
                int workerId = i + 1;
                workers.Add(Task.Run(async () =>
                {
                    foreach (var item in queue.GetConsumingEnumerable(ct))
                    {
                        await ProcessItemAsync(item, workerId, ct);
                    }
                }, ct));
            }

            // Wait for all work complete
            await Task.WhenAll(workers);
        }

        private async Task ProcessItemAsync(MInput input,int workerId,CancellationToken ct)
        {
            // Check null
            if (input.SelectedKeywords == null || input.SelectedKeywords.Count == 0)
            {
                Console.WriteLine($"{input.BrowserId} - {input.ProfileId}: null keyword.");
                return;
            }

           await RunHumanReactAsync(input);
        }

        private void ShowThreadInfo()
        {
            int cpuThreads = Environment.ProcessorCount;
            lblThreadStt.Text = $"{cpuThreads:N0}";

            maxThread = cpuThreads;
        }

        private void GenerateDefaultSetting()
        {
            mSet = new MSet(1, 10, 2, 1, DateTime.Now, (int)ERunType.THREAD, 1, 1);

            numKeyword.DataBindings.Add("Value", mSet, "KeywordCount");
            numPageMin.DataBindings.Add("Value", mSet, "PageMin");
            numPageMax.DataBindings.Add("Value", mSet, "PageMax");
            numProduct.DataBindings.Add("Value", mSet, "ProductCount");
            numThread.DataBindings.Add("Value", mSet, "ThreadCount");
            numLike.DataBindings.Add("Value", mSet, "LikeCount");

            lblRunPrvStt.Text = "Lần chạy gần nhất:";
            lblRunNextStt.Text = "Lần chạy tiếp theo:";

            cboRunType.SelectedIndex = 0;
            SetControl();
            ShowThreadInfo();
        }

        private void numThread_ValueChanged(object sender, EventArgs e)
        {
            if(numThread.Value>maxThread)
            {
                MessageBox.Show($"Số luồng tối đa: {maxThread}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                numThread.Value = maxThread;
            }
        }

        private void btnReadInput_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Title = "Chọn file Excel",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx|All files (*.*)|*.*",
                Multiselect = false
            };

            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                inputs = ReadExcelToObject(ofd.FileName);
                gridMain.DataSource = inputs;
                MessageBox.Show($"Đã đọc {inputs.Count} dòng từ: {System.IO.Path.GetFileName(ofd.FileName)}",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc Excel: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static List<MInput> ReadExcelToObject(string filePath)
        {
            var wb = new XLWorkbook(filePath);
            var ws = wb.Worksheets.First();

            List<MInput> inputList = new List<MInput>();

            var dt = new DataTable(ws.Name);

            // Xác định vùng dữ liệu thực
            var range = ws.RangeUsed(); // có thể null nếu sheet trống
            if (range == null) return inputList;

            var firstRow = range.FirstRowUsed();
            var colCount = range.ColumnCount();
            var rowCount = range.RowCount();
            var headerRow = firstRow.RowUsed();

            //Đọc dữ liệu từ dòng 2 đến hết
            var dataStartRow = headerRow.RowNumber() + 1;
            for (int r = dataStartRow; r < headerRow.RowNumber() + rowCount; r++)
            {
                var row = ws.Row(r);
                // Bỏ qua dòng trống
                if (row.Cells(1, colCount).All(c => string.IsNullOrWhiteSpace(c.GetString())))
                    continue;

                string browId = row.Cell(1).GetValue<string>();
                string profileId = row.Cell(2).GetValue<string>();
                string keywords = row.Cell(3).GetValue<string>();

                MInput input = new MInput(false,browId,profileId,keywords);
                inputList.Add(input);
            }

            return inputList;
        }
        
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (inputs == null || inputs.Count <= 0)
            {
                MessageBox.Show("Chưa nhập dữ liệu Input!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(cboRunType.SelectedIndex == 1)
            {
                foreach(MInput input in inputs)
                {
                    input.IsSelected = true;
                }    
            }    

            isRunning = true;
            SetControl();
            StartTimer();           
        }

        public List<IWebElement> GetRandomProducts(IWebDriver driver, MWeb web, int number)
        {
            // Get all products
            var products = driver.FindElements(By.XPath(web.ProductXPath)).ToList();

            if (products.Count <= number)
                return products;

            // Get random product
            Random rand = new Random();

            var randomProduct = products
                .OrderBy(x => rand.Next())
                .Take(number)
                .ToList();

            return randomProduct;
        }

        private async Task RunHumanReactAsync(MInput input)
        {   
            //Create log
            List<MLogger> logs = new List<MLogger>();

            //Prepare adspower
            var adsClient = new AdsPowerClient("http://local.adspower.net:50325");
            var seleniumHelper = new SeleniumHelper();
            var browser = new BrowserHelper(adsClient, seleniumHelper);

            IWebDriver driver = await browser.StartAndConnectProfileAsync(input.ProfileId);
            logs.Add(new MLogger(DateTime.Now, $"Start profile: {input.ProfileId}"));
            MWeb web = new MWeb(input.Website);
            browser.GoTo(web.Address);

            foreach (string keyword in input.SelectedKeywords)
            {               
                //Input keyword and click search
                Console.WriteLine($"Start:{DateTime.Now} - keyword:{keyword}");
                logs.Add(new MLogger(DateTime.Now, $"Start react keyword: {keyword}"));
                browser.SendKeyJS(By.XPath(web.SearchBarXPath), keyword);
                browser.Click(By.XPath(web.SearchButtonXPath));
                await Task.Delay(3000);

                List<MPage> reactPages = GeneratePages(mSet.ProductCount, mSet.PageMin, mSet.PageMax);
                int currentPage = 1;

                foreach(MPage page in reactPages)
                {
                    //Move to choosen page
                    while (currentPage == page.OrderNumber)
                    {
                        GotoNextPage(driver,web);
                        currentPage++;
                    }
                    
                    logs.Add(new MLogger(DateTime.Now, $"Goto page: {page.OrderNumber}"));

                    //Select random product
                    var products = GetRandomProducts(driver, web, page.ProductCount);

                    List<MProduct> mProducts = new List<MProduct>();

                    //Create MProduct
                    foreach (var product in products)
                    {
                        int i = 1;
                        MProduct mProduct = new MProduct($"Sản phẩm {i}", product, false, web.ButtonLikeXPath, driver);
                        mProducts.Add(mProduct);
                    }

                    SetLikeRandomProducts(mProducts, mSet.LikeCount);

                    List<MLogger> productLogs = new List<MLogger>();
                    //Run action with each product
                    foreach (var product in mProducts)
                    {
                        product.StartAction(out productLogs);
                    }

                    logs.AddRange(productLogs);

                }

                browser.ScrollToTop();
                Console.WriteLine($"End:{DateTime.Now} - keyword:{keyword}");
                logs.Add(new MLogger(DateTime.Now, $"Complete react keyword: {keyword}"));
                await Task.Delay(2000);

            }

            logs.Add(new MLogger(DateTime.Now, $"Complete profile: {input.ProfileId}"));
            driver.Quit();
            _ = browser.StopProfileAsync();
        }

        private void GotoNextPage(IWebDriver driver,MWeb web)
        {
            var nextPageElement = driver.FindElement(By.XPath(web.NextPageXpath));
            nextPageElement.Click();
        }

        private List<MPage> GeneratePages(int totalProducts, int startPage, int endPage)
        {
            var rand = new Random();
            int usedPages = rand.Next(startPage, endPage);
            Console.WriteLine($"{usedPages} trang sẽ được phân bổ sản phẩm");
            List<MPage> list = new List<MPage>();

            // Calculate product per page
            int baseCount = totalProducts / usedPages;
            int remainder = totalProducts % usedPages;

            for (int i = 1; i <= usedPages; i++)
            {
                int count = baseCount;

                if (remainder > 0)
                {
                    count++;
                    remainder--;
                }

                list.Add(new MPage(i, count));
            }

            return list;
        }

        private void SetLikeRandomProducts(List<MProduct> products, int likesToDo)
        {
            if (likesToDo <= 0)
            {
                return;
            }

            if (likesToDo > products.Count)
            {
                likesToDo = products.Count;
            }

            var rng = new Random();
            var indices = Enumerable.Range(0, products.Count).ToList();
            for (int i = indices.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (indices[i], indices[j]) = (indices[j], indices[i]);
            }

            var chosen = indices.Take(likesToDo).ToList();

            foreach (var idx in chosen)
                products[idx].HaveLikeClick = true;
        }

        private void StartTimer()
        {
            // Lấy giờ được chọn
            TimeSpan selectedTime = dtpStartTime.Value.TimeOfDay;
            DateTime now = DateTime.Now;
            DateTime todayTrigger = now.Date.Add(selectedTime);

            // Nếu thời gian đã qua trong ngày → đặt cho ngày mai
            if (todayTrigger <= now)
                todayTrigger = todayTrigger.AddDays(1);

            _nextTriggerTime = todayTrigger;
            lblRunNextStt.Text = $"Lần chạy tiếp theo: {_nextTriggerTime.Hour}:{_nextTriggerTime.Minute} - {_nextTriggerTime.Day}.{_nextTriggerTime.Month}.{_nextTriggerTime.Year}";
            _timer.Start();
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            

            lblRunPrvStt.Text = "Lần chạy gần nhất:";
            lblRunNextStt.Text = "Lần chạy tiếp theo:";

            _timer.Stop();

            isRunning = false;
            SetControl();            
        }

        private void SetControl()
        {
            btnEnd.Enabled = isRunning;
            btnStart.Enabled = !isRunning;
            btnReadInput.Enabled = !isRunning;
            gridMain.ReadOnly = isRunning;

            numPageMin.ReadOnly = !isRunning;
            numPageMax.ReadOnly = !isRunning;
            numLike.ReadOnly = !isRunning;
            numKeyword.ReadOnly = !isRunning;
            numProduct.ReadOnly = !isRunning;
            numThread.ReadOnly = !isRunning;
        }
    }
}
