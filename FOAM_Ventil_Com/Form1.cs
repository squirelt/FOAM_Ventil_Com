using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace FOAM_Ventil_Com
{
    public partial class Form1 : Form
    {

        byte[] digitalValue;
        int count;
        int offset;
        int prescaler;
        double clock;
        double frequency;
        double duty;
        double analog_value;
        double adc_value;
        double MAX_POS = 5;
        double MIN_POS = -5;
        byte[] receiveBuffer;
        float position;




        public Form1()
        {
            InitializeComponent();
            digitalValue = new byte[5];
            receiveBuffer = new byte[5];
            count = 5;
            offset = 0;
            prescaler = 1;
            clock = 80000000;

        }



        private void btnOpen_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.PortName = cmbComPort.Text;
                serialPort1.BaudRate = Convert.ToInt32(cmbBaudRate.Text);
                serialPort1.DataBits = Convert.ToInt32(cmbDataBits.Text);
                serialPort1.StopBits = (StopBits)Enum.Parse(typeof(StopBits), cmbStopBits.Text);
                serialPort1.Parity = (Parity)Enum.Parse(typeof(Parity), cmbParityBits.Text);
                serialPort1.Open();
                progressBar1.Value = 100;
                serialPort1.ReceivedBytesThreshold = 3;

                //serialPort1.DataReceived += serialPort1_DataReceived;

                this.Invoke(new EventHandler(btnGetValue_Click));
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            String[] ports = SerialPort.GetPortNames();
            cmbComPort.Items.AddRange(ports);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                {
                    serialPort1.Close();
                    progressBar1.Value = 0;
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnGetValue_Click(object sender, EventArgs e)
        {

            try
            {
                // fetch all the system status data from the mikrokontroller
                serialPort1.ReceivedBytesThreshold = 3;
                count = 3;
                offset = 0;

                // frequency
                byte high = (byte)0;
                byte low = (byte)0;
                byte[] sendData = new byte[3];

                sendData[0] = 0xFF;
                sendData[1] = high;
                sendData[2] = low;


                serialPort1.Write(sendData, 0, sendData.Length);




            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            serialPort1.Read(receiveBuffer, offset, count);


            this.Invoke(new EventHandler(ShowData));


        }


        private void ShowData(object sender, EventArgs e)
        {



            //frequency = Math.Round(clock / (prescaler * ConcatData(digitalValue[2], digitalValue[1])), 3) / 1000;
            //txtActualValueFrequency.Text = frequency.ToString();

            digitalValue[0] = receiveBuffer[0];
            digitalValue[1] = receiveBuffer[1];
            digitalValue[2] = receiveBuffer[2];
            digitalValue[3] = receiveBuffer[3];

            position = BitConverter.ToSingle(digitalValue, 0);

            txtActualValueFrequency.Text = position.ToString();

        }

        private static int ConcatData(byte lowByte, byte highByte)
        {
            int result = 0;
            result = highByte << 8;
            result += lowByte;
            return result;


        }



        private void btnSetPosition_Click(object sender, EventArgs e)
        {
            try
            {
                float set_position = Convert.ToSingle(txtResult.Text);


                if ((set_position > MIN_POS) && (set_position < MAX_POS))
                {
                    serialPort1.ReceivedBytesThreshold = 5;
                    count = 5;
                    offset = 0;


                    //UInt32 value = Convert.ToUInt32(clock / (prescaler * set_frequency));

                    //UInt32 low_value = value & 0xFF;
                    //UInt32 high_value = value >> 8;

                    ////byte high = (byte)high_value;
                    ////byte low = (byte)low_value;
                    //byte c = (byte)129;



                    byte[] valueInByte = BitConverter.GetBytes(set_position);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0xFF;
                    sendData[3] = valueInByte[3];
                    sendData[2] = valueInByte[2];
                    sendData[1] = valueInByte[1];
                    sendData[0] = valueInByte[0];


                    //sendData[0] = c;
                    //sendData[1] = high;
                    //sendData[2] = low;

                    serialPort1.Write(sendData, 0, sendData.Length);
                }
                else
                {
                    MessageBox.Show("The selected value doesn't match the range", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }





        private void btnRefresh_Click(object sender, EventArgs e)
        {
            cmbComPort.Items.Clear();
            String[] ports = SerialPort.GetPortNames();
            cmbComPort.Items.AddRange(ports);
        }

        private void cmbComPort_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void txtActualValueFrequency_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
