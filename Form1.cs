namespace LAB1_HABAGAT_
{
    public partial class Form1 : Form
    {
        private readonly Smart_Device[] _devices = new Smart_Device[3];
        public Form1()
        {
            _devices[0] = new SmartLight("SL1", "Living Room Light", 50);
            _devices[1] = new SmartThermostat("ST1", "Bedroom Thermostat", 22.0);
            _devices[2] = new SmartLight("SL2", "Kitchen Light", 75);
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) 
        {

            _devices[0].executePrimaryFunction();
            labelSL1.Text = _devices[0].DeviceName;
            labelSL2.Text = _devices[1].DeviceName;
            labelSL3.Text = _devices[2].DeviceName;

            buttonSL1.Text = _devices[0].Status ? "Turn Off" : "Turn On";
            buttonST1.Text = _devices[1].Status ? "Turn Off" : "Turn On";
            buttonSL2.Text = _devices[2].Status ? "Turn Off" : "Turn On";


            progressBarSL1.Value = ((SmartLight)_devices[0]).BrightnessLevel; 
            progressBarST1.Value = (int)((SmartThermostat)_devices[1]).TemperatureSetting;
            progressBarSL2.Value = ((SmartLight)_devices[2]).BrightnessLevel;

        }
        
    }
}
