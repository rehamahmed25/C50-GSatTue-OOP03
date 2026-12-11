namespace C50_GSatTue_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Driver driver = new Driver();

            DeliveryCenter center = new DeliveryCenter();

            StandardShipment standard = new StandardShipment();

            ExpressShipment express = new ExpressShipment();

            InternationalShipment international = new InternationalShipment();



            DeliveryHelper.PrintShipmentDetails(standard);

            DeliveryHelper.PrintShipmentDetails(express);

            DeliveryHelper.PrintShipmentDetails(international);


            standard.UpdateWeight(80);

            standard.UpdateWeight(90, 50);

            Shipment[] shipments = new Shipment[3];

            shipments[0] = standard;
            shipments[1] = express;
            shipments[2] = international;


            CompletedShipment completed = new CompletedShipment();
        }
    }
}
