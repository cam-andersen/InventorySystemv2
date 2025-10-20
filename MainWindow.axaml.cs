using Avalonia.Controls;
using Avalonia.Interactivity;

namespace InventorySystemv2;

public partial class MainWindow : Window
{
    private readonly Item HydraulicPumpOil = new BulkItem
        { Name = "hydraulic pump oil", PricePerUnit = 59m, MeasurementUnit = "L" };

    private readonly Item PlcModule = new UnitItem { Name = "PLC module", PricePerUnit = 1250m, Weight = 1m };

    //We create the items where motor and module are sold in items indicated by the m and oil are
    //sold by liters indicated by l
    private readonly Item ServoMotor = new UnitItem { Name = "servo motor", PricePerUnit = 2100m, Weight = 2m };

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        //This is a customer where we create an order for her. The end code is adding
        //this order to the orderbook
        var alice = new Customer("Alice");
        var o1 = new Order();
        o1.OrderLines.Add(new OrderLine(ServoMotor, 1));
        o1.OrderLines.Add(new OrderLine(PlcModule, 2));
        alice.CreateOrder(OrderBook, o1);

        //This is also an order
        var bob = new Customer("Bob");
        var o2 = new Order();
        o2.OrderLines.Add(new OrderLine(HydraulicPumpOil, 15));
        bob.CreateOrder(OrderBook, o2);
    }

    public OrderBook OrderBook { get; } = new();

    //Runs the button when clicked
    public void ProcessNextOrder_OnClick(object? sender, RoutedEventArgs e)
    {
        ProcessNextOrder();
    }

    //When pressing the button "process next order", the first order queued will be
    //moved to processed and the total revenue will be increaed with the orders value
    public void ProcessNextOrder()
    {
        OrderBook.ProcessNextOrder();
    }
}