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
using System.Diagnostics;


using Ivi.Visa.Interop;



namespace FOAM_Ventil_Com
{
    

    public partial class Form1 : Form
    {

        byte[] digitalValue;
        int count;
        int nr_of_receive_bytes;
        int rxcount;
        int prescaler;
        double clock;
        double frequency;
        double duty;
        double analog_value;
        double adc_value;
        double MAX_POS = 5.1 * 16;
        double MIN_POS = -5.1 * 16;
        double MAX_STEP = 0.015;
        double MIN_STEP = -0.015;
        double MIN_STEPPER_SPEED = 0.5;
        double MAX_STEPPER_SPEED = 60;
        double MIN_FORCE = -100;
        double MAX_FORCE = 100;
        double MIN_POS_REL = -1;
        double MAX_POS_REL = 1;
        byte[] receiveBuffer;
        float position;
        float[] f_trajectory_buffer;
        betriebsmodus mode;
        DataTable table;
        Color ZHAW_Color;
        string path_log_files_dir;
        StreamWriter sw;
        StreamWriter sw_force;
        string file_name;
        Stopwatch stopwatch;
        Ivi.Visa.Interop.ResourceManager rm;
        public const int nr_of_outlist_items = 14;
        double current_u;
        double current_v;
        double current_w;
        int current_ready;
        string visa_device;
        int control_active;





        string[] error_codes = new string[20]{
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Manual Mode not supported",
            "Manual Mode not supported",
            "Manual Mode not supported",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC",
            "Transmit Error on uC" };



        List<string> str_outlist = new List<string>();


        public enum betriebsmodus
        {
            e_normal_mode,
            e_trajectory_mode
        }

        string[] str_outlist_names = new[]
            {
                "temp 0", // 0
                "temp 1", // 1
                "temp 2", // 2
                "temp 3", // 3
                "temp 4", // 4
                "x_pm",   // 5
                "x_abs_soll", // 6: desired absolut position of piston
                "x_abs_ist",  // 7: actual absolute position of piston
                "current_u",   //8: current u 
                "current_v",   //9: current v
                "current_w",   //10: current w
                "x_piston_rel", //11: relative position of piston
                "force_meas",   // 12: measured force
                "phi",          //13: phi 
            };

        float[] outlist_values = new float[nr_of_outlist_items];      // array that corresponds to values for selcted variables in outlist. 
        int[] outlist_selected = new int[nr_of_outlist_items];        // array that corresponds to selected variables in outlist
        int nr_of_selected_variables = 0;

        string[] str_dac1_names = new[]
        {
            "x_abs_soll",
            "x_abs_ist",
            "strom u",
            "strom v",
            "strom w",
            "x_stepper",
            "force soll",
            "force meas",
            "max_amp",
            "f_stell",
            "control on/off",
            "x_rel_piston",
        };

        string[] str_dac2_names = new[]
{
            "x_abs_soll",
            "x_abs_ist",
            "strom u",
            "strom v",
            "strom w",
            "x_stepper",
            "force soll",
            "force meas",
            "max_amp",
            "f_stell",
            "control on/off",
            "x_rel_piston",
        };

        int logging_enable = 0;
        //&u16_x_abs_soll, 	// position piston ist
        //&u16_x_abs_ist, 	// strom u
        //& u16_current_u, 	// strom v
        //&u16_current_v, 	// strom w
        //&u16_current_w, 	// position soll x_abs_soll
        //&u16_pos_stepper, 	// position stepper



        public Form1()
        {
            InitializeComponent();
            nr_of_receive_bytes = nr_of_outlist_items * 5;
            rxcount = 0;
            digitalValue = new byte[5];
            receiveBuffer = new byte[nr_of_receive_bytes];
            f_trajectory_buffer = new float[128];

            mode = betriebsmodus.e_normal_mode;
            //rbNormalMode.Checked = true;
            table = new DataTable();

            dataGridView1.RowsDefaultCellStyle.BackColor = Color.SteelBlue;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
        Color.LightSteelBlue;

            // define ZHAW Color
            ZHAW_Color = new Color();
            ZHAW_Color = Color.FromArgb(18, 102, 172);


            // set color of group boxes
            //asdf.ForeColor = ZHAW_Color;

            cmbVariableSelector.DataSource = str_outlist_names;

            cmbDAC1.DataSource = str_dac1_names;
            cmbDAC2.DataSource = str_dac2_names;

            // Create Directory for LogFiles if not available yet

            string currentDir = System.IO.Directory.GetCurrentDirectory();
            string path = Path.GetFullPath(currentDir);

            // search for directory with name LogFiles
            path_log_files_dir = path + "\\LogFiles";

            if (!Directory.Exists(path_log_files_dir))
            {
                // create directory
                Directory.CreateDirectory(path_log_files_dir);
            }

            stopwatch = new Stopwatch();



            rm = new Ivi.Visa.Interop.ResourceManager();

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

                //rxcount = 0;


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
            // load com ports to combo box
            String[] ports = SerialPort.GetPortNames();
            cmbComPort.Items.AddRange(ports);
            cmbComPort.SelectedIndex = 0;

            // load visa device names to combo box
            String[] devices = rm.FindRsrc("?*INSTR");

            cmbVisaResource.Items.AddRange(devices);
            cmbVisaResource.SelectedIndex = 0;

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



            rxcount += serialPort1.Read(receiveBuffer, rxcount, nr_of_receive_bytes - rxcount);

            if (rxcount < nr_of_receive_bytes) return;
            rxcount = 0;


            digitalValue[0] = receiveBuffer[0];
            digitalValue[1] = receiveBuffer[1];
            digitalValue[2] = receiveBuffer[2];
            digitalValue[3] = receiveBuffer[3];

            position = BitConverter.ToSingle(digitalValue, 0);

            switch (receiveBuffer[4])
            {
                case 0xE:
                    current_u = position;

                    digitalValue[0] = receiveBuffer[5];
                    digitalValue[1] = receiveBuffer[6];
                    digitalValue[2] = receiveBuffer[7];
                    digitalValue[3] = receiveBuffer[8];

                    position = BitConverter.ToSingle(digitalValue, 0);
                    current_v = position;

                    digitalValue[0] = receiveBuffer[10];
                    digitalValue[1] = receiveBuffer[11];
                    digitalValue[2] = receiveBuffer[12];
                    digitalValue[3] = receiveBuffer[13];

                    position = BitConverter.ToSingle(digitalValue, 0);
                    current_w = position;

                    Console.WriteLine("current_u: " + current_u.ToString());
                    Console.WriteLine("current_V: " + current_v.ToString());
                    Console.WriteLine("current_W: " + current_w.ToString());



                    current_ready = 1;
                    break;
                case 0xF:
                    current_v = position;
                   
                    break;
                case 0x10:
                    current_w = position;
                   
                    break;
                default:
                    this.Invoke(new EventHandler(ShowData));
                    break;
            }




        }


        private void ShowData(object sender, EventArgs e)
        {


            digitalValue[0] = receiveBuffer[0];
            digitalValue[1] = receiveBuffer[1];
            digitalValue[2] = receiveBuffer[2];
            digitalValue[3] = receiveBuffer[3];

            position = BitConverter.ToSingle(digitalValue, 0);


            switch (receiveBuffer[4])
            {
                case 0:
                    txtActualValuePosition.Text = position.ToString();
                    break;
                case 1:
                    txtActStepValue.Text = position.ToString();
                    break;
                case 2:
                    control_active = 1;
                    txtLogMessages.AppendText("Control started.\r\n");
                    break;
                case 3:
                    txtActPos.Text = position.ToString();
                    break;
                case 4:
                    txtLogMessages.AppendText("Trajectory send successful.\r\n");
                    break;
                case 5:
                    if (receiveBuffer[0] == 1)
                    {
                        txtLogMessages.AppendText("Trajectory mode set.\r\n");
                    }
                    else
                    {
                        txtLogMessages.AppendText("Normal mode set.\r\n");
                    }
                    break;
                case 6:
                    if (receiveBuffer[1] == 1)
                    {
                        string output_string = str_outlist_names[receiveBuffer[0]] + " added to outlist.\r\n";
                        txtLogMessages.AppendText(output_string);
                    }
                    else
                    {
                        string output_string = str_outlist_names[receiveBuffer[0]] + " removed from outlist.\r\n";
                        txtLogMessages.AppendText(output_string);
                    }
                    break;
                case 7:
                    txtActStepperPosition.Text = position.ToString();


                    break;
                case 8:
                    txtActStepperVelocity.Text = position.ToString();
                    break;
                case 9:
                    txtLogMessages.AppendText("Stepper manually started.\r\n");
                    break;
                case 10:
                    if (receiveBuffer[3] == 1)
                    {
                        txtLogMessages.AppendText("DAC1 variable set.\r\n");
                        txtDAC1Value.Text = str_dac1_names[receiveBuffer[0]];
                    }
                    else if (receiveBuffer[3] == 2)
                    {
                        txtLogMessages.AppendText("DAC2 variable set.\r\n");
                        txtDAC2Value.Text = str_dac2_names[receiveBuffer[0]];
                    }

                    break;
                case 0xEF: // outlist
                    int receive_buffer_index = 0;
                    float value;
                    for (int i = 0; i < nr_of_outlist_items; i++)
                    {
                        if (outlist_selected[i] == 1)
                        {
                            digitalValue[0] = receiveBuffer[receive_buffer_index * 5];
                            digitalValue[1] = receiveBuffer[receive_buffer_index * 5 + 1];
                            digitalValue[2] = receiveBuffer[receive_buffer_index * 5 + 2];
                            digitalValue[3] = receiveBuffer[receive_buffer_index * 5 + 3];

                            value = BitConverter.ToSingle(digitalValue, 0);
                            outlist_values[i] = value;

                            // write value to data grid view

                            // find row in which the name is abundant

                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                // body of foreach loop
                                if (row.Cells[0].Value.ToString().Equals(str_outlist_names[i]))
                                {
                                    row.Cells[1].Value = Math.Round(value, 3);

                                    if (str_outlist_names[i].Equals("current_u"))
                                    {
                                        current_u = Math.Round(value, 3);
                                    }

                                    if (str_outlist_names[i].Equals("current_v"))
                                    {
                                        current_v = Math.Round(value, 3);
                                    }

                                    if (str_outlist_names[i].Equals("current_w"))
                                    {
                                        current_w = Math.Round(value, 3);
                                    }
                                }
                            }

                            receive_buffer_index += 1;


                        }

                    }

                    // if logging is enabled write the values to the log file
                    if (logging_enable == 1)
                    {
                        // generate line according to outlist
                        string line = stopwatch.ElapsedMilliseconds.ToString();
                        for (int i = 0; i < str_outlist_names.Length; i++)
                        {
                            line += ";";
                            line += outlist_values[i];
                        }

                        // write line to file
                        sw.WriteLine(line);
                    }
                    break;
                case 0xB:
                    txtActPhase.Text = position.ToString();
                    break;
                case 0xC:
                    txtActMaxAmp.Text = position.ToString();
                    break;
                case 0x11:
                    txtForceSetAct.Text = position.ToString();
                    txtSetRelPosAct.Text = position.ToString();
                    break;
                case 0x13:
                    control_active = 0;
                    txtLogMessages.AppendText("Control stopped\r\n");
                    break;
                case 0x14:
                    txtKpAct.Text = position.ToString();
                    break;
                case 0x15:
                    txtKiAct.Text = position.ToString();
                    break;
                case 0x16:
                    txtKdAct.Text = position.ToString();
                    break;
                case 0xFF:
                    int index = (int)receiveBuffer[0];
                    MessageBox.Show(error_codes[index], "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;


                default:
                    txtLogMessages.AppendText("Unknown.\r\n");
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
            if (mode == betriebsmodus.e_trajectory_mode)
            {
                MessageBox.Show("normal mode not selected, control can not be started.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                try
                {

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

        private void btnGetActPos_Click(object sender, EventArgs e)
        {
            try
            {


                byte[] sendData = new byte[5];
                //sendData[4] = 0x3;
                sendData[4] = 0xE;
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
                        for (int i = 0; i < 128; i++)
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


            RadioButton rb = sender as RadioButton;

            if (rb != null && rb.Checked)
            {
                // change membervariable that indicates the mode
                mode = betriebsmodus.e_trajectory_mode;

                // enable all trajectory control elements
                txtFileName.Enabled = true;
                btnDurchsuchen.Enabled = true;
                btnSendTrajectory.Enabled = true;
                btnStartTrajectory.Enabled = true;

                // disable all normal mode control elements
                txtResult.Enabled = false;
                btnSetPosition.Enabled = false;
                txtActualValuePosition.Enabled = false;
                txtStepSize.Enabled = false;
                btnSetStep.Enabled = false;
                txtActStepValue.Enabled = false;
                btnStart.Enabled = false;
                try
                {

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

        }

        private void rbNormalMode_CheckedChanged(object sender, EventArgs e)
        {




            RadioButton rb = sender as RadioButton;

            if (rb != null && rb.Checked)
            {
                // change membervariable that indicates the mode
                mode = betriebsmodus.e_normal_mode;

                // enable all normal mode control elements
                txtResult.Enabled = true;
                btnSetPosition.Enabled = true;
                txtActualValuePosition.Enabled = true;
                txtStepSize.Enabled = true;
                btnSetStep.Enabled = true;
                txtActStepValue.Enabled = true;
                btnStart.Enabled = true;


                // disable all trajectory control elements
                txtFileName.Enabled = false;
                btnDurchsuchen.Enabled = false;
                btnSendTrajectory.Enabled = false;
                btnStartTrajectory.Enabled = false;

                try
                {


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
        }

        private void btnSendTrajectory_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < 128; i++)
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
            if (mode == betriebsmodus.e_normal_mode)
            {
                MessageBox.Show("trajectory mode not selected, control can not be started.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                try
                {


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

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // find out index of selected item

            int index = cmbVariableSelector.SelectedIndex;

            // check if this name is already in the outlist


            for (int i = 0; i < dataGridView1.RowCount; i++)
            {

                if (dataGridView1.Rows[i].Cells[0].Value.ToString().Equals(str_outlist_names[index]))
                {
                    MessageBox.Show("Variable already in outlist.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

            }



            // add row to data table for the selected variable
            //table.Rows.Add(str_outlist_names[index],0, false)

            int rowId = dataGridView1.Rows.Add();
            DataGridViewRow row = dataGridView1.Rows[rowId];

            row.Cells[0].Value = str_outlist_names[index];
            row.Cells[1].Value = 0.5;

            // mark outlist variable as selected
            outlist_selected[index] = 1;
            nr_of_selected_variables += 1;


            // add selected variable to outlist here
            str_outlist.Add(str_outlist_names[index]);

            // add selected variable to outlist on uC
            try
            {


                byte[] sendData = new byte[5];
                sendData[4] = 0x6;
                sendData[3] = 0x0;
                sendData[2] = 0x0;
                sendData[1] = 0x1;              // 1 inidcates that the variable is added to the outlist
                sendData[0] = (byte)index;

                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Console.WriteLine("THis did work!");
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index_row = dataGridView1.CurrentCell.RowIndex;
            int index_variable = Array.IndexOf(str_outlist_names, dataGridView1.Rows[index_row].Cells[0].Value.ToString());

            dataGridView1.Rows.RemoveAt(index_row);

            // remove from selected list
            outlist_selected[index_variable] = 0;
            nr_of_selected_variables -= 1;


            // remove from outlist on uC
            // add selected variable to outlist on uC
            try
            {


                byte[] sendData = new byte[5];
                sendData[4] = 0x6;
                sendData[3] = 0x0;
                sendData[2] = 0x0;
                sendData[1] = 0x0;                         // 0 in the second byte indicates, that the variable is removed
                sendData[0] = (byte)index_variable;

                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void btnStartStepperManual_Click(object sender, EventArgs e)
        {
            try
            {

                byte[] sendData = new byte[5];
                sendData[4] = 0x9;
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

        private void btnSetStepperTargetPos_Click(object sender, EventArgs e)
        {
            try
            {
                float set_position = Convert.ToSingle(txtTargetStepperPosition.Text);


                if ((set_position > MIN_POS) && (set_position < MAX_POS))
                {


                    byte[] valueInByte = BitConverter.GetBytes(set_position);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0x7;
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

        private void btnSetVelocityStepper_Click(object sender, EventArgs e)
        {
            
            try
            {

                float set_position = Convert.ToSingle(txtStepperVelocity.Text);

                if ((set_position > MIN_STEPPER_SPEED) && (set_position < MAX_STEPPER_SPEED))
                {


                    byte[] valueInByte = BitConverter.GetBytes(set_position);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0x8;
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

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void cmbDAC1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSetDAC1_Click(object sender, EventArgs e)
        {
            try
            {



                int index = cmbDAC1.SelectedIndex;



                byte[] sendData = new byte[5];
                sendData[4] = 0xA;
                sendData[3] = 0x1;
                sendData[2] = 0x0;
                sendData[1] = 0x0;
                sendData[0] = (byte)index;


                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSetDAC2_Click(object sender, EventArgs e)
        {
            try
            {



                int index = cmbDAC2.SelectedIndex;



                byte[] sendData = new byte[5];
                sendData[4] = 0xA;
                sendData[3] = 0x2;
                sendData[2] = 0x0;
                sendData[1] = 0x0;
                sendData[0] = (byte)index;


                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStartLog_Click(object sender, EventArgs e)
        {
            // generate file to write to
            file_name = "LogFile_" + DateTime.Now.ToFileTime() + ".txt";

            // concat working director path with filename to get full path
            string path_file = path_log_files_dir + "\\" + file_name;

            // create text file to write to
            sw = File.CreateText(file_name);

            // enable Auto flush of Stream Writer
            sw.AutoFlush = true;



            // write header to textfile

            string header = "timestamp;";

            for (int i = 0; i < str_outlist_names.Length; i++)
            {
                header += str_outlist_names[i];
                header += ";";

            }

            sw.WriteLine(header);


            // enable logging
            logging_enable = 1;

            // start stopwatch
            stopwatch.Start();





        }

        private void stopLog_Click(object sender, EventArgs e)
        {
            // disable logging
            logging_enable = 0;

            // close stream writer
            if (sw != null)
            {
                sw.Close();
                sw = null;
            }

            // stop the time
            stopwatch.Stop();

            // user message
            txtLogMessages.AppendText("Log File saved as " + file_name + ".\r\n");

        }

        private void btnSetMaxAmp_Click(object sender, EventArgs e)
        {

            float set_max_amp = Convert.ToSingle(txtSetMaxAmp.Text);

            v_set_max_amp(set_max_amp);
            

        }

        private void btnSetPhi_Click(object sender, EventArgs e)
        {
            float set_phi = Convert.ToSingle(txtSetPhi.Text);

            v_set_phi(set_phi);
        }

        private void groupBox9_Enter(object sender, EventArgs e)
        {

        }

        private void btnSweep_Click(object sender, EventArgs e)

        {

            visa_device = cmbVisaResource.SelectedItem.ToString();
            if (ckdSweepMaxAmp.Checked)
            {
                System.Threading.Thread t = new System.Threading.Thread(new System.Threading.ThreadStart(this.SweepMaxAmp));
                t.Start();
            }
            else
            {
                System.Threading.Thread t = new System.Threading.Thread(new System.Threading.ThreadStart(this.Sweep));
                t.Start();
            }
           

            
        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        public void CheckDMMError(FormattedIO488 myDmm)
        {
            myDmm.WriteString("SYST:ERR?", true);
            string errStr = myDmm.ReadString();
            if (errStr.Contains("No error")) //If no error, then return
                return;
            //If there is an error, read out all of the errors and return them in an exception
            else
            {
                string errStr2 = "";
                do
                {
                    myDmm.WriteString("SYST:ERR?", true);
                    errStr2 = myDmm.ReadString();
                    if (!errStr2.Contains("No error")) errStr = errStr + "\n" + errStr2;

                } while (!errStr2.Contains("No error"));
                throw new Exception("Exception: Encountered system error(s)\n" + errStr);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void v_set_max_amp(float set_max_amp)
        {
            try
            {



                if ((set_max_amp >= 0) && (set_max_amp <= 1))
                {


                    byte[] valueInByte = BitConverter.GetBytes(set_max_amp);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0xC;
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

        private void v_set_phi(float set_phi)
        {
            try
            {



                if ((set_phi >= 0) && (set_phi <= 360))
                {


                    byte[] valueInByte = BitConverter.GetBytes(set_phi);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0xB;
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

        private void v_poll_current_values(byte control_byte)
        {
            try
            {
                byte[] sendData = new byte[5];
                sendData[4] = control_byte;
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

        private void Sweep()
        {
            // check if serial port is open, otherwise stop process
            if (!serialPort1.IsOpen)
            {
                MessageBox.Show("Serial Port not open. ");
                return;
            }

            // open resource
            
            Console.WriteLine(visa_device);

            Ivi.Visa.Interop.FormattedIO488 myDmm = new Ivi.Visa.Interop.FormattedIO488(); //Open a new Formatted IO 488 session
            myDmm.IO = (IMessage)rm.Open(visa_device, AccessMode.NO_LOCK, 2000, ""); //Open up a handle to the DMM with a 2 second timeout
            //myDmm.IO.Timeout = 3000; //You can also set your timeout by doing this command, sets to 3 seconds

            // preparation of device
            myDmm.IO.Clear(); //Send a device clear first to stop any measurements in process
            myDmm.WriteString("*RST", true); //Reset the device
            myDmm.WriteString("*IDN?", true); //Get the IDN string
            string IDN = myDmm.ReadString();
            Console.WriteLine(IDN); //report the DMM's identity
            myDmm.WriteString("CONF:VOLT:DC", true);
            //DmmClass.CheckDMMError(myDmm); //Check if the DMM has any errors
            myDmm.WriteString("READ?", true);
            float dc_value = Convert.ToSingle(myDmm.ReadString());
            CheckDMMError(myDmm);

            // preparation of file which is saved
            // generate file to write to
            file_name = "Force_characteristics_Piston_" + DateTime.Now.ToFileTime() + ".txt";

            // concat working director path with filename to get full path
            string path_file = path_log_files_dir + "\\" + file_name;

            // create text file to write to
            sw_force = File.CreateText(file_name);

            // enable Auto flush of Stream Writer
            sw_force.AutoFlush = true;

            float delta_phi;
            float phi = 0;
            float max_amp;
            try
            {
                delta_phi = Convert.ToSingle(txtResolutionDeg.Text);
                max_amp = Convert.ToSingle(txtMaxAmpSweep.Text);//Convert.ToSingle(txtSetPhi.Text);//Convert.ToSingle(txtMaxAmpSweep.Text);
            }
            catch (Exception error)
            {
                MessageBox.Show("No value specified for either max amp and/or resolution deg.");
                // close resource
                myDmm.IO.Close();

                return;
            }


            v_set_max_amp(max_amp);

            string line = "phi;voltage (force)";
            sw_force.WriteLine(line);




            float value = 0;

            for (int i = 0; i < 1; i++)
            {
                phi = 0;
                value = 0;

                while (phi < 360)
                {
                    // adjust phi to get no operating point

                    v_set_phi(phi);

                    // update progress bar
                    value = phi / 360 * 100;
                    //ThreadSafe.SetValue(this.progressBar2, (int)phi/360*100);
                    this.Invoke((MethodInvoker)delegate {
                        progressBar2.Value = (int)(phi / 360 * 100);
                    });

                    // read dc value from dmm which corresponds to force
                    myDmm.WriteString("READ?", true);
                    dc_value = Convert.ToSingle(myDmm.ReadString());

                    Console.WriteLine(dc_value.ToString());

                    // poll current values

                    v_poll_current_values(0xE); // poll current u


                    System.Threading.Thread.Yield();



                    while (current_ready == 0) ;
                    current_ready = 1;



                    line = phi.ToString() + ";" + dc_value.ToString() + ";" + current_u.ToString() + ";" + current_v.ToString() + ";" + current_w.ToString();
                    sw_force.WriteLine(line);



                    phi += delta_phi;
                }
                

            }

            



            this.Invoke((MethodInvoker)delegate {
                progressBar2.Value = 100;
            });


            // close file
            // close stream writer
            if (sw_force != null)
            {
                sw_force.Close();
                sw_force = null;
            }



            this.Invoke((MethodInvoker)delegate
            {
                // user message
                txtLogMessages.AppendText("Force characteristics saved as " + file_name + ".\r\n");
            });

            // lower current again
            v_set_max_amp(0.1f);

            // close resource
            myDmm.IO.Close();

        }

        private void btnSetStepperTargetPos_Click_1(object sender, EventArgs e)
        {
            try
            {
                float set_position = Convert.ToSingle(txtTargetStepperPosition.Text);


                if ((set_position > MIN_POS) && (set_position < MAX_POS))
                {


                    byte[] valueInByte = BitConverter.GetBytes(set_position);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0x7;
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

        private void btnSetVelocityStepper_Click_1(object sender, EventArgs e)
        {
            try
            {

                float set_position = Convert.ToSingle(txtStepperVelocity.Text);

                if ((set_position > MIN_STEPPER_SPEED) && (set_position < MAX_STEPPER_SPEED))
                {


                    byte[] valueInByte = BitConverter.GetBytes(set_position);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0x8;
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

        private void btnStartStepperManual_Click_1(object sender, EventArgs e)
        {
            try
            {

                byte[] sendData = new byte[5];
                sendData[4] = 0x9;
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

        private void btnForceSet_Click(object sender, EventArgs e)
        {
            try
            {

                float set_force = Convert.ToSingle(txtForceSet.Text);

                if ((set_force > MIN_FORCE) && (set_force < MAX_FORCE))
                {


                    byte[] valueInByte = BitConverter.GetBytes(set_force);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0x11;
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

        private void txtForceSet_TextChanged(object sender, EventArgs e)
        {

        }

        private void SweepMaxAmp()
        {
            // check if serial port is open, otherwise stop process
            if (!serialPort1.IsOpen)
            {
                MessageBox.Show("Serial Port not open. ");
                return;
            }

            // open resource

            Console.WriteLine(visa_device);

            Ivi.Visa.Interop.FormattedIO488 myDmm = new Ivi.Visa.Interop.FormattedIO488(); //Open a new Formatted IO 488 session
            myDmm.IO = (IMessage)rm.Open(visa_device, AccessMode.NO_LOCK, 2000, ""); //Open up a handle to the DMM with a 2 second timeout
            //myDmm.IO.Timeout = 3000; //You can also set your timeout by doing this command, sets to 3 seconds

            // preparation of device
            myDmm.IO.Clear(); //Send a device clear first to stop any measurements in process
            myDmm.WriteString("*RST", true); //Reset the device
            myDmm.WriteString("*IDN?", true); //Get the IDN string
            string IDN = myDmm.ReadString();
            Console.WriteLine(IDN); //report the DMM's identity
            myDmm.WriteString("CONF:VOLT:DC", true);
            //DmmClass.CheckDMMError(myDmm); //Check if the DMM has any errors
            myDmm.WriteString("READ?", true);
            float dc_value = Convert.ToSingle(myDmm.ReadString());
            CheckDMMError(myDmm);

            // preparation of file which is saved
            // generate file to write to
            file_name = "Force_characteristics_Piston_" + DateTime.Now.ToFileTime() + ".txt";

            // concat working director path with filename to get full path
            string path_file = path_log_files_dir + "\\" + file_name;

            // create text file to write to
            sw_force = File.CreateText(file_name);

            // enable Auto flush of Stream Writer
            sw_force.AutoFlush = true;

            float phi = 0;
            float max_amp;
            try
            {
                phi = Convert.ToSingle(txtResolutionDeg.Text);
            }
            catch (Exception error)
            {
                MessageBox.Show("No value specified for either max amp and/or resolution deg.");
                // close resource
                myDmm.IO.Close();

                return;
            }


            //v_set_max_amp(max_amp);

            string line = "max_amp;voltage (force);current_u;current_v;current_w";
            sw_force.WriteLine(line);




            float value = 0;
            max_amp = 0.1f;
            for (int i = 0; i < 1; i++)
            {
                phi = 0;
                value = 0;

                while (max_amp<1)
                {
                    // adjust phi to get no operating point

                    v_set_max_amp(max_amp);

                    // update progress bar
                    value = max_amp/ 1 * 100;
                    //ThreadSafe.SetValue(this.progressBar2, (int)phi/360*100);
                    this.Invoke((MethodInvoker)delegate {
                        progressBar2.Value = (int)(value);
                    });

                    // read dc value from dmm which corresponds to force
                    myDmm.WriteString("READ?", true);
                    dc_value = Convert.ToSingle(myDmm.ReadString());

                    Console.WriteLine(dc_value.ToString());

                    // poll current values

                    v_poll_current_values(0xE); // poll current u


                    System.Threading.Thread.Yield();



                    while (current_ready == 0) ;
                    current_ready = 1;



                    line = max_amp.ToString() + ";" + dc_value.ToString() + ";" + current_u.ToString() + ";" + current_v.ToString() + ";" + current_w.ToString();
                    sw_force.WriteLine(line);



                    max_amp += 0.1f;
                }


            }





            this.Invoke((MethodInvoker)delegate {
                progressBar2.Value = 100;
            });


            // close file
            // close stream writer
            if (sw_force != null)
            {
                sw_force.Close();
                sw_force = null;
            }



            this.Invoke((MethodInvoker)delegate
            {
                // user message
                txtLogMessages.AppendText("Force characteristics saved as " + file_name + ".\r\n");
            });

            // lower current again
            v_set_max_amp(0.1f);

            // close resource
            myDmm.IO.Close();
        }

        private void btnStartForceControl_Click(object sender, EventArgs e)
        {
            try
            {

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

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {

                byte[] sendData = new byte[5];
                sendData[4] = 0x13;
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

        private void btnSetRelPosition_Click(object sender, EventArgs e)
        {
            try
            {

                float set_pos_rel = Convert.ToSingle(textBox4.Text);

                if ((set_pos_rel > MIN_POS_REL) && (set_pos_rel < MAX_POS_REL))
                {


                    byte[] valueInByte = BitConverter.GetBytes(set_pos_rel);
                    byte[] sendData = new byte[5];
                    sendData[4] = 0x11;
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

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnStartPosControl_Click(object sender, EventArgs e)
        {
            try
            {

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

        private void btnStopPosControl_Click(object sender, EventArgs e)
        {
            try
            {

                byte[] sendData = new byte[5];
                sendData[4] = 0x13;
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

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label50_Click(object sender, EventArgs e)
        {

        }

        private void btnSetKp_Click(object sender, EventArgs e)
        {
            if (control_active == 1)
            {
                MessageBox.Show("Control active, Stop Control First. ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {

                float kp= Convert.ToSingle(txtSetKp.Text);




                byte[] valueInByte = BitConverter.GetBytes(kp);
                byte[] sendData = new byte[5];
                sendData[4] = 0x14;
                sendData[3] = valueInByte[3];
                sendData[2] = valueInByte[2];
                sendData[1] = valueInByte[1];
                sendData[0] = valueInByte[0];


                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSetKi_Click(object sender, EventArgs e)
        {
            if (control_active == 1)
            {
                MessageBox.Show("Control active, Stop Control First. ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {

                float ki = Convert.ToSingle(txtSetKi.Text);

                byte[] valueInByte = BitConverter.GetBytes(ki);
                byte[] sendData = new byte[5];
                sendData[4] = 0x15;
                sendData[3] = valueInByte[3];
                sendData[2] = valueInByte[2];
                sendData[1] = valueInByte[1];
                sendData[0] = valueInByte[0];


                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSetKd_Click(object sender, EventArgs e)
        {
            if (control_active == 1)
            {
                MessageBox.Show("Control active, Stop Control First. ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {

                float kd = Convert.ToSingle(txtSetKd.Text);

                byte[] valueInByte = BitConverter.GetBytes(kd);
                byte[] sendData = new byte[5];
                sendData[4] = 0x16;
                sendData[3] = valueInByte[3];
                sendData[2] = valueInByte[2];
                sendData[1] = valueInByte[1];
                sendData[0] = valueInByte[0];


                serialPort1.Write(sendData, 0, sendData.Length);

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }
}
