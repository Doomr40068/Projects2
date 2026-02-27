using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using DynamicData;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using TaskOneThemes.Data;
using TaskOneThemes.Model;

namespace TaskOneThemes.ViewModels;

public class MainViewModel : ViewModelBase
{
    [Reactive] public ThemeVariant ThemeApp { get; set; } = ThemeVariant.Default;
    [Reactive] public ObservableCollection<string> Items { get; set; }
    [Reactive] public ObservableCollection<Menus> ListItems { get; set; }
    [Reactive] public ObservableCollection<Menus> ListItemsShop { get; set; }
    [Reactive] public ObservableCollection<Menus> SearchResults { get; set; }
    [Reactive] public int SelInd { get; set; } = 2;
    [Reactive] public bool IsLoading { get; set; } = true;
    [Reactive] public bool IsSearchVisible { get; set; } = false;
    [Reactive] public bool En { get; set; } = false;
    [Reactive] public bool ShopVisible { get; set; } = true;
    [Reactive] public bool ListShopVisible { get; set; } = false;
    [Reactive] public string SearchText { get; set; } = "";
    [Reactive] public string Cost { get; set; } = "";
    [Reactive] public int Costing { get; set; } = 0;

    [Reactive] public bool IsMainContentEnabled { get; set; } = true;

    [Reactive] public ICommand StaticCardCommand { get; }
    [Reactive] public ICommand DeleteCardCommand { get; }
    [Reactive] public ICommand RefreshCommand { get; }
    [Reactive] public ICommand Search { get; set; }
    [Reactive] public ICommand SaurSearch { get; set; }
    [Reactive] public ICommand BurSearch { get; set; }
    [Reactive] public ICommand CakeSearch { get; set; }
    [Reactive] public ICommand PizzaSearch { get; set; }
    [Reactive] public ICommand SaladSearch { get; set; }
    [Reactive] public ICommand CloseSearchс { get; set; }
    [Reactive] public ICommand OpenSearchCommand { get; set; }
    [Reactive] public ICommand CloseSearchCommand { get; set; }
    [Reactive] public ICommand PerformSearchCommand { get; set; }
    [Reactive] public ICommand Order { get; set; }

    public bool HasNoSearchResults => IsSearchVisible && SearchResults != null && !SearchResults.Any();

    public MainViewModel()
    {
        OpenSearchCommand = ReactiveCommand.Create(OpenSearch);
        CloseSearchCommand = ReactiveCommand.Create(CloseSearch);
        PerformSearchCommand = ReactiveCommand.Create(PerformSearch);
        SaurSearch = ReactiveCommand.Create(ButtonClickRefresh);
        BurSearch = ReactiveCommand.Create(BurgerClickRefresh);
        CakeSearch = ReactiveCommand.Create(CakeClickRefresh);
        PizzaSearch = ReactiveCommand.Create(PizzaClickRefresh);
        SaladSearch = ReactiveCommand.Create(SaladClickRefresh);
        Order = ReactiveCommand.Create(Ordering);

        ListItems = new ObservableCollection<Menus>();
        SearchResults = new ObservableCollection<Menus>();
        ListItemsShop = new ObservableCollection<Menus>();
        Items = new ObservableCollection<string> { "Light", "Dark", "System" };

        StaticCardCommand = ReactiveCommand.Create<string>(OnCardClicked);
        DeleteCardCommand = ReactiveCommand.Create<string>(DelCardClicked);
        RefreshCommand = ReactiveCommand.Create(async () => await LoadMenuData());

        this.WhenAnyValue(x => x.SelInd).Subscribe(ApplyTheme);

        this.WhenAnyValue(x => x.SearchText)
            .Throttle(TimeSpan.FromMilliseconds(300))
            .Subscribe(_ => PerformSearch());

        Task.Run(InitializeApp);
    }

    private async Task InitializeApp()
    {
        try
        {
            Debug.WriteLine("=== STARTING APP ===");
            await LoadMenuData();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"❌ INIT ERROR: {ex}");
        }
        finally
        {
            IsLoading = false;
        }
    }
    
    public async void ButtonClickRefresh()
    {
        string name = "shaurma";
        var results = ListItems.Where(item => item.CommandParameter.ToLower().Contains(name.ToLower())).ToList();
        ListItems.Clear();
        foreach (var item in results)
        {
            ListItems.Add(item);
        }
    }

    public async void BurgerClickRefresh()
    {
        string name = "burger";
        var results = ListItems.Where(item => item.CommandParameter.ToLower().Contains(name.ToLower())).ToList();
        ListItems.Clear();
        foreach (var item in results)
        {
            ListItems.Add(item);
        }
    }

    public async void PizzaClickRefresh()
    {
        string name = "pizza";
        var results = ListItems.Where(item => item.CommandParameter.ToLower().Contains(name.ToLower())).ToList();
        ListItems.Clear();
        foreach (var item in results)
        {
            ListItems.Add(item);
        }
    }

    public async void CakeClickRefresh()
    {
        string name = "cake";
        var results = ListItems.Where(item => item.CommandParameter.ToLower().Contains(name.ToLower())).ToList();
        ListItems.Clear();
        foreach (var item in results)
        {
            ListItems.Add(item);
        }
    }

    public async void SaladClickRefresh()
    {
        string name = "salad";
        var results = ListItems.Where(item => item.CommandParameter.ToLower().Contains(name.ToLower())).ToList();
        ListItems.Clear();
        foreach (var item in results)
        {
            ListItems.Add(item);
        }
    }

    public async void DelCardClicked(string cardType)
    {
        var selectedItem = ListItemsShop.FirstOrDefault(item => item.CommandParameter == cardType);
        ListItemsShop.Remove(selectedItem);
        Costing-= selectedItem.Price;
        Cost = $"Стоимость:  {Costing} руб";
    }

    private async Task LoadMenuData()
    {
        try
        {
            Debug.WriteLine($"=== LOAD MENU DATA STARTED ===");
            Debug.WriteLine($"Platform: {(OperatingSystem.IsAndroid() ? "Android" : "Windows")}");

            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                ListItems.Clear();
                IsLoading = true;
            });

            using var context = new DBcontext();

            Debug.WriteLine("1. Ensuring database is created...");
            try
            {
                var created = await context.Database.EnsureCreatedAsync();
                Debug.WriteLine($"   Database ensured: {created}");
            }
            catch (Exception createEx)
            {
                Debug.WriteLine($"   EnsureCreated error: {createEx.Message}");
            }

            try
            {
                var count = context.menuProduct.Count();
                Debug.WriteLine($"2. Items in database: {count}");
            }
            catch (Exception countEx)
            {
                Debug.WriteLine($"   Count error: {countEx.Message}");
                await CreateTableManually(context);
            }

            var countAfter = context.menuProduct.Count();
            Debug.WriteLine($"3. Final items count: {countAfter}");

            if (countAfter == 0)
            {
                Debug.WriteLine("4. Database is EMPTY - adding test data...");
                await AddTestData(context);
                countAfter = context.menuProduct.Count();
                Debug.WriteLine($"5. After AddTestData: {countAfter} items in database");
            }
            else
            {
                Debug.WriteLine("4. Database has data, skipping test data");
            }

            var menus = context.menuProduct.ToList();
            Debug.WriteLine($"6. Final load: {menus.Count} items from DB");

            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                foreach (var menu in menus)
                {
                    ListItems.Add(menu);
                    Debug.WriteLine($"   Added: {menu.Title} (Price: {menu.Price})");
                }
                Debug.WriteLine($"7. ListItems count: {ListItems.Count}");

                Debug.WriteLine($"8. UI ListItems count: {ListItems.Count}");
            });

            Debug.WriteLine($"=== LOAD MENU DATA COMPLETED ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"❌ LOAD ERROR: {ex}");

            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                ListItems.Clear();
                ListItems.Add(new Menus { Title = "Тестовый товар", Description = "База данных недоступна", Price = 100, CommandParameter = "test" });
            });
        }
        finally
        {
            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                IsLoading = false;
                Debug.WriteLine($"9. IsLoading set to: {IsLoading}");
            });
        }
    }

    private async Task CreateTableManually(DBcontext context)
    {
        try
        {
            Debug.WriteLine("   Creating table manually...");

            await context.Database.ExecuteSqlRawAsync(@"
            CREATE TABLE IF NOT EXISTS Menus (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Description TEXT,
                Price INTEGER,
                ImageSource TEXT,
                CommandParameter TEXT
            )");

            Debug.WriteLine("   Table created manually");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"   Manual table creation error: {ex.Message}");
        }
    }

    private async Task AddTestData(DBcontext context)
    {
        try
        {
            Debug.WriteLine("   AddTestData: Starting...");

            var existingCount = context.menuProduct.Count();
            if (existingCount > 0)
            {
                Debug.WriteLine($"   AddTestData: Database already has {existingCount} items, skipping");
                return;
            }

            var testData = new[]
            {
                new Menus { Title = "Шаурма", Description = "SpicYYYYY", Price=290, ImageSource = "avares://TaskOneThemes/Assets/Orange.png", CommandParameter = "shaurma" },
                new Menus { Title = "Бургер", Description = "Сочный бургер",Price=200, ImageSource = "avares://TaskOneThemes/Assets/burger.png", CommandParameter = "burger" },
                new Menus { Title = "Торт", Description = "Вишневый торт",Price=500, ImageSource = "avares://TaskOneThemes/Assets/cake.png", CommandParameter = "cake" },
                new Menus { Title = "Пицца", Description = "Пепперони",Price=369, ImageSource = "avares://TaskOneThemes/Assets/pizza.png", CommandParameter = "pizza" },
                new Menus { Title = "Салат", Description = "Свежий салат",Price=89, ImageSource = "avares://TaskOneThemes/Assets/salad.png", CommandParameter = "salad" }
            };

            Debug.WriteLine("   AddTestData: Adding 5 test items...");
            await context.menuProduct.AddRangeAsync(testData);

            Debug.WriteLine("   AddTestData: Saving to database...");
            var saved = await context.SaveChangesAsync();
            Debug.WriteLine($"   AddTestData: SaveChangesAsync completed, affected: {saved} rows");

            var afterCount = context.menuProduct.Count();
            Debug.WriteLine($"   AddTestData: After save - {afterCount} items in database");

            if (afterCount == 0)
            {
                Debug.WriteLine("❌ AddTestData: CRITICAL ERROR - no items saved to database!");
            }
            else
            {
                Debug.WriteLine($"✅ AddTestData: Successfully added {afterCount} items");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"❌ ADD DATA ERROR: {ex}");
        }
    }

    private void OpenSearch()
    {
        IsSearchVisible = true;
        IsMainContentEnabled = false;
        SearchText = "";
        PerformSearch();

    }

    private void CloseSearch()
    {
        IsSearchVisible = false;
        IsMainContentEnabled = true;
        SearchText = "";
        SearchResults.Clear();
    }

    private async void Ordering()
    {
        var mes = MessageBoxManager.GetMessageBoxStandard("Заказ","Вы уверены?\n Вы можете добавить ещё что нибудь!",ButtonEnum.YesNo);
        var result = await mes.ShowAsync();
        if (result == ButtonResult.Yes)
        {
            Costing = 0;
            ShopVisible = true;
            ListShopVisible = false;
            ListItemsShop.Clear();
            En = false;
        }
    }

    private void PerformSearch()
    {
        if (ListItems == null || !ListItems.Any())
            return;

        try
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                SearchResults.Clear();
                foreach (var item in ListItems)
                {
                    SearchResults.Add(item);
                }
                Debug.WriteLine($"Search: Showing all {ListItems.Count} items");
            }
            else
            {
                var results = ListItems
                    .Where(item => item.Title.ToLower().Contains(SearchText.ToLower()))
                    .ToList();

                SearchResults.Clear();
                foreach (var item in results)
                {
                    SearchResults.Add(item);
                }
                Debug.WriteLine($"Search: Found {results.Count} items for '{SearchText}'");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"❌ SEARCH ERROR: {ex.Message}");
        }
    }

    private async void OnCardClicked(string cardType)
    {
        string message = cardType switch
        {
            "shaurma" => "SpicYYYYY\nPrice: 290 руб.",
            "burger" => "Burger\nPrice: 200 rub.",
            "cake" => "Cake Cherry\nPrice: 500 rub.",
            "pizza" => "Piperoni\nPrice: 369 rub.",
            "salad" => "fresh\nPrice: 89 rub.",
            _ => "Nameless"
        };

        try
        {
            var messageBox = MessageBoxManager.GetMessageBoxStandard("Info", message, ButtonEnum.YesNo);
            var result = await messageBox.ShowAsync();
            if (result == ButtonResult.Yes)
            {
                var selectedItem = ListItems.FirstOrDefault(item => item.CommandParameter == cardType);
                if (selectedItem != null)
                {
                    ListItemsShop.Add(selectedItem);
                    En = true;
                    Costing += selectedItem.Price;
                    Cost = $"Стоимость:  {Costing} руб";
                    var successMessage = MessageBoxManager.GetMessageBoxStandard(
                        "Успешно!",
                        $"Товар '{selectedItem.Title}' добавлен в корзину!",
                        ButtonEnum.Ok);
                    ShopVisible = false;
                    ListShopVisible = true;
                    await successMessage.ShowAsync();
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"❌ DIALOG ERROR: {ex.Message}");
        }
    }

    private void ApplyTheme(int selectedIndex)
    {
        switch (selectedIndex)
        {
            case 0:
                ThemeApp = ThemeVariant.Light;
                break;
            case 1:
                ThemeApp = ThemeVariant.Dark;
                break;
            case 2:
                ThemeApp = ThemeVariant.Default;
                break;
        }

        if (Application.Current != null)
        {
            Application.Current.RequestedThemeVariant = ThemeApp;
        }
    }
}