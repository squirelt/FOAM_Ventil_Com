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
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;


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
        double MAX_STEP = 0.015;
        double MIN_STEP = -0.015;
        byte[] receiveBuffer;
        float position;
        float[] f_trajectory_buffer;
        betriebsmodus mode;


        public enum betriebsmodus
        {
            e_normal_mode,
            e_trajectory_mode
        }



        public Form1()
        {
            InitializeComponent();
            digitalValue = new byte[5];
            receiveBuffer = new byte[5];
            f_trajectory_buffer = new float[128];
            count = 5;
            mode = betriebsmodus.e_normal_mode;
            //rbNormalMode.Checked = true;


           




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

                //this.Invoke(new EventHandler(btnGetValue_Click));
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


            digitalValue[0] = receiveBuffer[0];
            digitalValue[1] = receiveBuffer[1];
            digitalValue[2] = receiveBuffer[2];
            digitalValue[3] = receiveBuffer[3];

            position = BitConverter.ToSingle(digitalValue, 0);

           
            switch(receiveBuffer[4])
            {
                case 0:
                    txtActualValuePosition.Text = position.ToString();
                break;
                case 1:
                    txtActStepValue.Text = position.ToString();
                break;
                case 2:
                    txtLogMessages.AppendText("Control started.\n");
                    break;
                case 3:
                    txtActPos.Text = position.ToString();
                break;
                case 4:
                    txtLogMessages.AppendText("Trajectory send successful.\n");
                    break;
                default:
                    break;
            }
                
        
            

            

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

                    byte[] valueInByte = BitConverter.GetBytes(set_position);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0x0;
                    sendData[3] = valueInByte[3];
                    sendData[2] = valueInByte[2];
                    sendData[1] = valueInByte[1];
                    sendData[0] = valueInByte[0];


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

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnSetStep_Click(object sender, EventArgs e)
        {
            try
            {
                float set_step = Convert.ToSingle(txtStepSize.Text);


                if ((set_step > MIN_POS) && (set_step < MAX_POS))
                {
                    serialPort1.ReceivedBytesThreshold = 5;
                    count = 5;
                    offset = 0;


                    byte[] valueInByte = BitConverter.GetBytes(set_step);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0x1;
                    sendData[3] = valueInByte[3];
                    sendData[2] = valueInByte[2];
                    sendData[1] = valueInByte[1];
                    sendData[0] = valueInByte[0];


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

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.ReceivedBytesThreshold = 5;
                count = 5;
                offset = 0;

                byte[] sendData = new byte[5];
                sendData[4] = 0x2;
                sendData[3] = 0x0;
                sendData[2] = 0x0;
                sendData[1] = 0x0;
                sendData[0] = 0x0;

                serialPort1.Write(sendData, 0, sendData.Length);
                      
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGetActPos_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.ReceivedBytesThreshold = 5;
                count = 5;
                offset = 0;

                byte[] sendData = new byte[5];
                sendData[4] = 0x3;
                sendData[3] = 0x0;
                sendData[2] = 0x0;
                sendData[1] = 0x0;
                sendData[0] = 0x0;

                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void btnDurchsuchen_Click(object sender, EventArgs e)
        {
            // Show the dialog and get result.
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK) // Test result.
            {
                // display file name in txtFileName
                txtFileName.Text = openFileDialog1.SafeFileName;
                // Load values in buffer
                using (var reader = new StreamReader(openFileDialog1.FileName))
                {
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var values = line.Split(',');
                        for (int i = 0; i<128; i++)
                        {
                            f_trajectory_buffer[i] = float.Parse(values[i]);
                        }
                        

                    }
                }

                // visualize trajektorie
                chart1.Series.Clear();
                chart1.Titles.Add("Trajektorie");

                Series series = chart1.Series.Add("Trajektorie");
                series.IsValueShownAsLabel = false;
                series.ChartType = SeriesChartType.Spline;
                series.Points.DataBindY(f_trajectory_buffer);

                //chart1.ChartAreas(0).axisX.title = "t";
                //chart1.ChartAreas(0).axisX.title = "mm";


            }
            Console.WriteLine(result); // <-- For debugging use.
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            mode = betriebsmodus.e_trajectory_mode;
            try
            {
                serialPort1.ReceivedBytesThreshold = 5;
                count = 5;
                offset = 0;

                byte[] sendData = new byte[5];
                sendData[4] = 0x5;                                  // control byte 5 corresponds to v_set_operation_mode on uC
                sendData[3] = 0x0;                                  // byte not used
                sendData[2] = 0x0;                                  // byte not used
                sendData[1] = 0x0;                                  // byte not used
                sendData[0] = 0x1;                                  // lowest data byte = 1 corresponds to trajectory mode on uC

                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void rbNormalMode_CheckedChanged(object sender, EventArgs e)
        {
            // change membervariable that indicates the mode
            mode = betriebsmodus.e_normal_mode;
            try
            {
                serialPort1.ReceivedBytesThreshold = 5;
                count = 5;
                offset = 0;

                byte[] sendData = new byte[5];
                sendData[4] = 0x5;                                  // control byte 5 corresponds to v_set_operation_mode on uC
                sendData[3] = 0x0;                                  // byte not used
                sendData[2] = 0x0;                                  // byte not used
                sendData[1] = 0x0;                                  // byte not used
                sendData[0] = 0x0;                                  // lowest data byte = 0 corresponds to normal mode on uC

                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSendTrajectory_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i<128; i++)
                {
                    byte[] valueInByte = BitConverter.GetBytes(f_trajectory_buffer[i]);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0x4;
                    sendData[3] = valueInByte[3];
                    sendData[2] = valueInByte[2];
                    sendData[1] = valueInByte[1];
                    sendData[0] = valueInByte[0];

                    serialPort1.Write(sendData, 0, sendData.Length);
                }
                

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStartTrajectory_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.ReceivedBytesThreshold = 5;
                count = 5;
                offset = 0;

                byte[] sendData = new byte[5];
                sendData[4] = 0x2;
                sendData[3] = 0x0;
                sendData[2] = 0x0;
                sendData[1] = 0x0;
                sendData[0] = 0x0;

                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
