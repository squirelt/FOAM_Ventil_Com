
namespace FOAM_Ventil_Com
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnOpen = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbParityBits = new System.Windows.Forms.ComboBox();
            this.cmbStopBits = new System.Windows.Forms.ComboBox();
            this.cmbDataBits = new System.Windows.Forms.ComboBox();
            this.cmbBaudRate = new System.Windows.Forms.ComboBox();
            this.cmbComPort = new System.Windows.Forms.ComboBox();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.txtResult = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnSetPosition = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblActualValueFrequ = new System.Windows.Forms.Label();
            this.lblActualValueDuty = new System.Windows.Forms.Label();
            this.lblActualValueAnalog = new System.Windows.Forms.Label();
            this.txtActualValuePosition = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtActStepValue = new System.Windows.Forms.TextBox();
            this.btnSetStep = new System.Windows.Forms.Button();
            this.txtStepSize = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.btnGetActPos = new System.Windows.Forms.Button();
            this.rbTrajectory = new System.Windows.Forms.RadioButton();
            this.txtActPos = new System.Windows.Forms.TextBox();
            this.rbNormalMode = new System.Windows.Forms.RadioButton();
            this.label16 = new System.Windows.Forms.Label();
            this.asdf = new System.Windows.Forms.GroupBox();
            this.btnStartTrajectory = new System.Windows.Forms.Button();
            this.btnSendTrajectory = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnDurchsuchen = new System.Windows.Forms.Button();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.txtLogMessages = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.cmbDAC2 = new System.Windows.Forms.ComboBox();
            this.txtDAC2Value = new System.Windows.Forms.TextBox();
            this.txtDAC1Value = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.btnSetDAC2 = new System.Windows.Forms.Button();
            this.btnSetDAC1 = new System.Windows.Forms.Button();
            this.cmbDAC1 = new System.Windows.Forms.ComboBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.label27 = new System.Windows.Forms.Label();
            this.stopLog = new System.Windows.Forms.Button();
            this.btnStartLog = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.add_to_plot = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnAdd = new System.Windows.Forms.Button();
            this.cmbVariableSelector = new System.Windows.Forms.ComboBox();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.label29 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.btnSetPhi = new System.Windows.Forms.Button();
            this.txtActPhase = new System.Windows.Forms.TextBox();
            this.txtSetPhi = new System.Windows.Forms.TextBox();
            this.btnSetMaxAmp = new System.Windows.Forms.Button();
            this.txtActMaxAmp = new System.Windows.Forms.TextBox();
            this.txtSetMaxAmp = new System.Windows.Forms.TextBox();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.ckdSweepMaxAmp = new System.Windows.Forms.CheckBox();
            this.progressBar2 = new System.Windows.Forms.ProgressBar();
            this.txtResolutionDeg = new System.Windows.Forms.TextBox();
            this.label33 = new System.Windows.Forms.Label();
            this.cmbVisaResource = new System.Windows.Forms.ComboBox();
            this.label31 = new System.Windows.Forms.Label();
            this.txtMaxAmpSweep = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.btnSweep = new System.Windows.Forms.Button();
            this.tabPosControl = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.btnStartStepperManual = new System.Windows.Forms.Button();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.txtActStepperVelocity = new System.Windows.Forms.TextBox();
            this.btnSetVelocityStepper = new System.Windows.Forms.Button();
            this.txtStepperVelocity = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.txtActStepperPosition = new System.Windows.Forms.TextBox();
            this.txtTargetStepperPosition = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.btnSetStepperTargetPos = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label32 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label42 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.btnStartForceControl = new System.Windows.Forms.Button();
            this.label35 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.txtForceSetAct = new System.Windows.Forms.TextBox();
            this.txtForceSet = new System.Windows.Forms.TextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.btnForceSet = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox12 = new System.Windows.Forms.GroupBox();
            this.btnStopPosControl = new System.Windows.Forms.Button();
            this.btnStartPosControl = new System.Windows.Forms.Button();
            this.label43 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.txtSetRelPosAct = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label47 = new System.Windows.Forms.Label();
            this.btnSetRelPosition = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.groupBox13 = new System.Windows.Forms.GroupBox();
            this.label48 = new System.Windows.Forms.Label();
            this.label49 = new System.Windows.Forms.Label();
            this.txtKpAct = new System.Windows.Forms.TextBox();
            this.txtSetKp = new System.Windows.Forms.TextBox();
            this.label52 = new System.Windows.Forms.Label();
            this.btnSetKp = new System.Windows.Forms.Button();
            this.txtSetKi = new System.Windows.Forms.TextBox();
            this.btnSetKi = new System.Windows.Forms.Button();
            this.txtKiAct = new System.Windows.Forms.TextBox();
            this.txtSetKd = new System.Windows.Forms.TextBox();
            this.btnSetKd = new System.Windows.Forms.Button();
            this.txtKdAct = new System.Windows.Forms.TextBox();
            this.label50 = new System.Windows.Forms.Label();
            this.label51 = new System.Windows.Forms.Label();
            this.label53 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.asdf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox8.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.tabPosControl.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox11.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.groupBox12.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.groupBox13.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.progressBar1);
            this.groupBox1.Controls.Add(this.btnRefresh);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btnClose);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btnOpen);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmbParityBits);
            this.groupBox1.Controls.Add(this.cmbStopBits);
            this.groupBox1.Controls.Add(this.cmbDataBits);
            this.groupBox1.Controls.Add(this.cmbBaudRate);
            this.groupBox1.Controls.Add(this.cmbComPort);
            this.groupBox1.Location = new System.Drawing.Point(17, 11);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(1);
            this.groupBox1.Size = new System.Drawing.Size(202, 293);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Com Port Control";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(85, 238);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(1);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(95, 22);
            this.progressBar1.TabIndex = 2;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(139, 22);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(1);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(52, 21);
            this.btnRefresh.TabIndex = 10;
            this.btnRefresh.Text = "refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(39, 173);
            this.label5.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Parity Bits";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(139, 205);
            this.btnClose.Margin = new System.Windows.Forms.Padding(1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(40, 21);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(40, 145);
            this.label4.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Stop Bits";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(39, 114);
            this.label3.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Data Bits";
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(85, 205);
            this.btnOpen.Margin = new System.Windows.Forms.Padding(1);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(42, 21);
            this.btnOpen.TabIndex = 0;
            this.btnOpen.Text = "open";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 88);
            this.label2.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Baudrate";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(39, 62);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Com Port";
            // 
            // cmbParityBits
            // 
            this.cmbParityBits.FormattingEnabled = true;
            this.cmbParityBits.Items.AddRange(new object[] {
            "None",
            "Even",
            "Odd"});
            this.cmbParityBits.Location = new System.Drawing.Point(100, 165);
            this.cmbParityBits.Margin = new System.Windows.Forms.Padding(1);
            this.cmbParityBits.Name = "cmbParityBits";
            this.cmbParityBits.Size = new System.Drawing.Size(91, 21);
            this.cmbParityBits.TabIndex = 4;
            this.cmbParityBits.Text = "None";
            // 
            // cmbStopBits
            // 
            this.cmbStopBits.FormattingEnabled = true;
            this.cmbStopBits.Items.AddRange(new object[] {
            "1",
            "2"});
            this.cmbStopBits.Location = new System.Drawing.Point(100, 137);
            this.cmbStopBits.Margin = new System.Windows.Forms.Padding(1);
            this.cmbStopBits.Name = "cmbStopBits";
            this.cmbStopBits.Size = new System.Drawing.Size(91, 21);
            this.cmbStopBits.TabIndex = 3;
            this.cmbStopBits.Text = "1";
            // 
            // cmbDataBits
            // 
            this.cmbDataBits.FormattingEnabled = true;
            this.cmbDataBits.Items.AddRange(new object[] {
            "6",
            "7",
            "8"});
            this.cmbDataBits.Location = new System.Drawing.Point(100, 106);
            this.cmbDataBits.Margin = new System.Windows.Forms.Padding(1);
            this.cmbDataBits.Name = "cmbDataBits";
            this.cmbDataBits.Size = new System.Drawing.Size(91, 21);
            this.cmbDataBits.TabIndex = 2;
            this.cmbDataBits.Text = "8";
            // 
            // cmbBaudRate
            // 
            this.cmbBaudRate.FormattingEnabled = true;
            this.cmbBaudRate.Items.AddRange(new object[] {
            "115200",
            "9600",
            "4800",
            "2400"});
            this.cmbBaudRate.Location = new System.Drawing.Point(100, 80);
            this.cmbBaudRate.Margin = new System.Windows.Forms.Padding(1);
            this.cmbBaudRate.Name = "cmbBaudRate";
            this.cmbBaudRate.Size = new System.Drawing.Size(91, 21);
            this.cmbBaudRate.TabIndex = 1;
            this.cmbBaudRate.Text = "115200";
            // 
            // cmbComPort
            // 
            this.cmbComPort.FormattingEnabled = true;
            this.cmbComPort.Location = new System.Drawing.Point(100, 54);
            this.cmbComPort.Margin = new System.Windows.Forms.Padding(1);
            this.cmbComPort.Name = "cmbComPort";
            this.cmbComPort.Size = new System.Drawing.Size(91, 21);
            this.cmbComPort.TabIndex = 0;
            this.cmbComPort.SelectedIndexChanged += new System.EventHandler(this.cmbComPort_SelectedIndexChanged);
            // 
            // serialPort1
            // 
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(9, 57);
            this.txtResult.Margin = new System.Windows.Forms.Padding(1);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(95, 20);
            this.txtResult.TabIndex = 2;
            this.txtResult.TextChanged += new System.EventHandler(this.txtResult_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 20);
            this.label6.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(132, 13);
            this.label6.TabIndex = 3;
            this.label6.Text = "Target Position Piston";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // btnSetPosition
            // 
            this.btnSetPosition.Location = new System.Drawing.Point(121, 57);
            this.btnSetPosition.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetPosition.Name = "btnSetPosition";
            this.btnSetPosition.Size = new System.Drawing.Size(42, 21);
            this.btnSetPosition.TabIndex = 8;
            this.btnSetPosition.Text = "set";
            this.btnSetPosition.UseVisualStyleBackColor = true;
            this.btnSetPosition.Click += new System.EventHandler(this.btnSetPosition_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(188, 24);
            this.label9.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(74, 13);
            this.label9.TabIndex = 11;
            this.label9.Text = "Aktueller Wert";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(418, 50);
            this.label10.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(0, 13);
            this.label10.TabIndex = 12;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(64, 52);
            this.label11.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(0, 13);
            this.label11.TabIndex = 13;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(81, 2);
            this.label12.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(0, 13);
            this.label12.TabIndex = 14;
            // 
            // lblActualValueFrequ
            // 
            this.lblActualValueFrequ.AutoSize = true;
            this.lblActualValueFrequ.Location = new System.Drawing.Point(420, 49);
            this.lblActualValueFrequ.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblActualValueFrequ.Name = "lblActualValueFrequ";
            this.lblActualValueFrequ.Size = new System.Drawing.Size(0, 13);
            this.lblActualValueFrequ.TabIndex = 15;
            // 
            // lblActualValueDuty
            // 
            this.lblActualValueDuty.AutoSize = true;
            this.lblActualValueDuty.Location = new System.Drawing.Point(64, 49);
            this.lblActualValueDuty.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblActualValueDuty.Name = "lblActualValueDuty";
            this.lblActualValueDuty.Size = new System.Drawing.Size(0, 13);
            this.lblActualValueDuty.TabIndex = 16;
            // 
            // lblActualValueAnalog
            // 
            this.lblActualValueAnalog.AutoSize = true;
            this.lblActualValueAnalog.Location = new System.Drawing.Point(83, 2);
            this.lblActualValueAnalog.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblActualValueAnalog.Name = "lblActualValueAnalog";
            this.lblActualValueAnalog.Size = new System.Drawing.Size(0, 13);
            this.lblActualValueAnalog.TabIndex = 17;
            // 
            // txtActualValuePosition
            // 
            this.txtActualValuePosition.Location = new System.Drawing.Point(187, 57);
            this.txtActualValuePosition.Margin = new System.Windows.Forms.Padding(1);
            this.txtActualValuePosition.Name = "txtActualValuePosition";
            this.txtActualValuePosition.Size = new System.Drawing.Size(95, 20);
            this.txtActualValuePosition.TabIndex = 18;
            this.txtActualValuePosition.TextChanged += new System.EventHandler(this.txtActualValueFrequency_TextChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(15, 37);
            this.label14.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(60, 13);
            this.label14.TabIndex = 22;
            this.label14.Text = "-5 bis 5 mm";
            this.label14.Click += new System.EventHandler(this.label14_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnStart);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.txtActStepValue);
            this.groupBox3.Controls.Add(this.btnSetStep);
            this.groupBox3.Controls.Add(this.txtStepSize);
            this.groupBox3.Controls.Add(this.lblActualValueAnalog);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.txtActualValuePosition);
            this.groupBox3.Controls.Add(this.txtResult);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.btnSetPosition);
            this.groupBox3.Location = new System.Drawing.Point(236, 13);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(302, 214);
            this.groupBox3.TabIndex = 23;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Normal Mode ";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(240, 162);
            this.btnStart.Margin = new System.Windows.Forms.Padding(1);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(42, 21);
            this.btnStart.TabIndex = 28;
            this.btnStart.Text = "start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(15, 104);
            this.label8.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 13);
            this.label8.TabIndex = 27;
            this.label8.Text = "max ?";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 85);
            this.label7.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 13);
            this.label7.TabIndex = 26;
            this.label7.Text = "Step Size";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // txtActStepValue
            // 
            this.txtActStepValue.Location = new System.Drawing.Point(185, 123);
            this.txtActStepValue.Margin = new System.Windows.Forms.Padding(1);
            this.txtActStepValue.Name = "txtActStepValue";
            this.txtActStepValue.Size = new System.Drawing.Size(95, 20);
            this.txtActStepValue.TabIndex = 25;
            // 
            // btnSetStep
            // 
            this.btnSetStep.Location = new System.Drawing.Point(121, 122);
            this.btnSetStep.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetStep.Name = "btnSetStep";
            this.btnSetStep.Size = new System.Drawing.Size(42, 21);
            this.btnSetStep.TabIndex = 24;
            this.btnSetStep.Text = "set";
            this.btnSetStep.UseVisualStyleBackColor = true;
            this.btnSetStep.Click += new System.EventHandler(this.btnSetStep_Click);
            // 
            // txtStepSize
            // 
            this.txtStepSize.Location = new System.Drawing.Point(9, 122);
            this.txtStepSize.Margin = new System.Windows.Forms.Padding(1);
            this.txtStepSize.Name = "txtStepSize";
            this.txtStepSize.Size = new System.Drawing.Size(95, 20);
            this.txtStepSize.TabIndex = 23;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Controls.Add(this.btnGetActPos);
            this.groupBox4.Controls.Add(this.rbTrajectory);
            this.groupBox4.Controls.Add(this.txtActPos);
            this.groupBox4.Controls.Add(this.rbNormalMode);
            this.groupBox4.Controls.Add(this.label16);
            this.groupBox4.Controls.Add(this.lblActualValueDuty);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Location = new System.Drawing.Point(17, 316);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(201, 153);
            this.groupBox4.TabIndex = 24;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "System Configuration";
            this.groupBox4.Enter += new System.EventHandler(this.groupBox4_Enter);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(8, 86);
            this.label13.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(141, 13);
            this.label13.TabIndex = 28;
            this.label13.Text = "Aktuelle Position Piston";
            // 
            // btnGetActPos
            // 
            this.btnGetActPos.Location = new System.Drawing.Point(107, 109);
            this.btnGetActPos.Margin = new System.Windows.Forms.Padding(1);
            this.btnGetActPos.Name = "btnGetActPos";
            this.btnGetActPos.Size = new System.Drawing.Size(42, 21);
            this.btnGetActPos.TabIndex = 29;
            this.btnGetActPos.Text = "get";
            this.btnGetActPos.UseVisualStyleBackColor = true;
            this.btnGetActPos.Click += new System.EventHandler(this.btnGetActPos_Click);
            // 
            // rbTrajectory
            // 
            this.rbTrajectory.AutoSize = true;
            this.rbTrajectory.Location = new System.Drawing.Point(104, 49);
            this.rbTrajectory.Name = "rbTrajectory";
            this.rbTrajectory.Size = new System.Drawing.Size(72, 17);
            this.rbTrajectory.TabIndex = 31;
            this.rbTrajectory.TabStop = true;
            this.rbTrajectory.Text = "Trajectory";
            this.rbTrajectory.UseVisualStyleBackColor = true;
            this.rbTrajectory.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // txtActPos
            // 
            this.txtActPos.Location = new System.Drawing.Point(5, 110);
            this.txtActPos.Margin = new System.Windows.Forms.Padding(1);
            this.txtActPos.Name = "txtActPos";
            this.txtActPos.Size = new System.Drawing.Size(87, 20);
            this.txtActPos.TabIndex = 28;
            // 
            // rbNormalMode
            // 
            this.rbNormalMode.AutoSize = true;
            this.rbNormalMode.Location = new System.Drawing.Point(11, 50);
            this.rbNormalMode.Name = "rbNormalMode";
            this.rbNormalMode.Size = new System.Drawing.Size(88, 17);
            this.rbNormalMode.TabIndex = 29;
            this.rbNormalMode.TabStop = true;
            this.rbNormalMode.Text = "Normal Mode";
            this.rbNormalMode.UseVisualStyleBackColor = true;
            this.rbNormalMode.CheckedChanged += new System.EventHandler(this.rbNormalMode_CheckedChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(8, 25);
            this.label16.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(97, 13);
            this.label16.TabIndex = 30;
            this.label16.Text = "Operating Mode";
            this.label16.Click += new System.EventHandler(this.label16_Click);
            // 
            // asdf
            // 
            this.asdf.Controls.Add(this.btnStartTrajectory);
            this.asdf.Controls.Add(this.btnSendTrajectory);
            this.asdf.Controls.Add(this.chart1);
            this.asdf.Controls.Add(this.btnDurchsuchen);
            this.asdf.Controls.Add(this.txtFileName);
            this.asdf.Controls.Add(this.label15);
            this.asdf.ForeColor = System.Drawing.Color.Black;
            this.asdf.Location = new System.Drawing.Point(236, 233);
            this.asdf.Name = "asdf";
            this.asdf.Size = new System.Drawing.Size(302, 298);
            this.asdf.TabIndex = 25;
            this.asdf.TabStop = false;
            this.asdf.Text = "Trajectory Mode";
            // 
            // btnStartTrajectory
            // 
            this.btnStartTrajectory.Location = new System.Drawing.Point(238, 83);
            this.btnStartTrajectory.Margin = new System.Windows.Forms.Padding(1);
            this.btnStartTrajectory.Name = "btnStartTrajectory";
            this.btnStartTrajectory.Size = new System.Drawing.Size(42, 21);
            this.btnStartTrajectory.TabIndex = 31;
            this.btnStartTrajectory.Text = "start";
            this.btnStartTrajectory.UseVisualStyleBackColor = true;
            this.btnStartTrajectory.Click += new System.EventHandler(this.btnStartTrajectory_Click);
            // 
            // btnSendTrajectory
            // 
            this.btnSendTrajectory.Location = new System.Drawing.Point(185, 83);
            this.btnSendTrajectory.Margin = new System.Windows.Forms.Padding(1);
            this.btnSendTrajectory.Name = "btnSendTrajectory";
            this.btnSendTrajectory.Size = new System.Drawing.Size(42, 21);
            this.btnSendTrajectory.TabIndex = 30;
            this.btnSendTrajectory.Text = "send";
            this.btnSendTrajectory.UseVisualStyleBackColor = true;
            this.btnSendTrajectory.Click += new System.EventHandler(this.btnSendTrajectory_Click);
            // 
            // chart1
            // 
            chartArea5.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea5);
            legend5.Enabled = false;
            legend5.Name = "Legend1";
            this.chart1.Legends.Add(legend5);
            this.chart1.Location = new System.Drawing.Point(18, 124);
            this.chart1.Name = "chart1";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            this.chart1.Series.Add(series5);
            this.chart1.Size = new System.Drawing.Size(262, 152);
            this.chart1.TabIndex = 26;
            this.chart1.Text = "chart1";
            // 
            // btnDurchsuchen
            // 
            this.btnDurchsuchen.Location = new System.Drawing.Point(18, 83);
            this.btnDurchsuchen.Margin = new System.Windows.Forms.Padding(1);
            this.btnDurchsuchen.Name = "btnDurchsuchen";
            this.btnDurchsuchen.Size = new System.Drawing.Size(86, 21);
            this.btnDurchsuchen.TabIndex = 29;
            this.btnDurchsuchen.Text = "Durchsuchen";
            this.btnDurchsuchen.UseVisualStyleBackColor = true;
            this.btnDurchsuchen.Click += new System.EventHandler(this.btnDurchsuchen_Click);
            // 
            // txtFileName
            // 
            this.txtFileName.Location = new System.Drawing.Point(18, 51);
            this.txtFileName.Margin = new System.Windows.Forms.Padding(1);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Size = new System.Drawing.Size(264, 20);
            this.txtFileName.TabIndex = 29;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(15, 25);
            this.label15.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(177, 13);
            this.label15.TabIndex = 4;
            this.label15.Text = "Lade Trajektorie von .csv File";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.Filter = "CSV files (*.csv)|*.csv";
            this.openFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
            // 
            // txtLogMessages
            // 
            this.txtLogMessages.Location = new System.Drawing.Point(4, 17);
            this.txtLogMessages.Margin = new System.Windows.Forms.Padding(1);
            this.txtLogMessages.Multiline = true;
            this.txtLogMessages.Name = "txtLogMessages";
            this.txtLogMessages.Size = new System.Drawing.Size(308, 225);
            this.txtLogMessages.TabIndex = 26;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtLogMessages);
            this.groupBox2.Location = new System.Drawing.Point(1041, 284);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(316, 247);
            this.groupBox2.TabIndex = 27;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Messages";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.cmbDAC2);
            this.groupBox5.Controls.Add(this.txtDAC2Value);
            this.groupBox5.Controls.Add(this.txtDAC1Value);
            this.groupBox5.Controls.Add(this.label26);
            this.groupBox5.Controls.Add(this.btnSetDAC2);
            this.groupBox5.Controls.Add(this.btnSetDAC1);
            this.groupBox5.Controls.Add(this.cmbDAC1);
            this.groupBox5.Controls.Add(this.label18);
            this.groupBox5.Controls.Add(this.label17);
            this.groupBox5.Location = new System.Drawing.Point(553, 13);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(471, 117);
            this.groupBox5.TabIndex = 28;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "DAC control";
            // 
            // cmbDAC2
            // 
            this.cmbDAC2.FormattingEnabled = true;
            this.cmbDAC2.Location = new System.Drawing.Point(7, 83);
            this.cmbDAC2.Name = "cmbDAC2";
            this.cmbDAC2.Size = new System.Drawing.Size(153, 21);
            this.cmbDAC2.TabIndex = 39;
            // 
            // txtDAC2Value
            // 
            this.txtDAC2Value.Location = new System.Drawing.Point(261, 82);
            this.txtDAC2Value.Margin = new System.Windows.Forms.Padding(1);
            this.txtDAC2Value.Name = "txtDAC2Value";
            this.txtDAC2Value.Size = new System.Drawing.Size(95, 20);
            this.txtDAC2Value.TabIndex = 29;
            // 
            // txtDAC1Value
            // 
            this.txtDAC1Value.Location = new System.Drawing.Point(261, 36);
            this.txtDAC1Value.Margin = new System.Windows.Forms.Padding(1);
            this.txtDAC1Value.Name = "txtDAC1Value";
            this.txtDAC1Value.Size = new System.Drawing.Size(95, 20);
            this.txtDAC1Value.TabIndex = 29;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(270, 17);
            this.label26.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(86, 13);
            this.label26.TabIndex = 38;
            this.label26.Text = "Aktuelle Variable";
            this.label26.Click += new System.EventHandler(this.label26_Click);
            // 
            // btnSetDAC2
            // 
            this.btnSetDAC2.Location = new System.Drawing.Point(175, 82);
            this.btnSetDAC2.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetDAC2.Name = "btnSetDAC2";
            this.btnSetDAC2.Size = new System.Drawing.Size(42, 21);
            this.btnSetDAC2.TabIndex = 37;
            this.btnSetDAC2.Text = "set";
            this.btnSetDAC2.UseVisualStyleBackColor = true;
            this.btnSetDAC2.Click += new System.EventHandler(this.btnSetDAC2_Click);
            // 
            // btnSetDAC1
            // 
            this.btnSetDAC1.Location = new System.Drawing.Point(175, 32);
            this.btnSetDAC1.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetDAC1.Name = "btnSetDAC1";
            this.btnSetDAC1.Size = new System.Drawing.Size(42, 21);
            this.btnSetDAC1.TabIndex = 36;
            this.btnSetDAC1.Text = "set";
            this.btnSetDAC1.UseVisualStyleBackColor = true;
            this.btnSetDAC1.Click += new System.EventHandler(this.btnSetDAC1_Click);
            // 
            // cmbDAC1
            // 
            this.cmbDAC1.FormattingEnabled = true;
            this.cmbDAC1.Location = new System.Drawing.Point(7, 33);
            this.cmbDAC1.Name = "cmbDAC1";
            this.cmbDAC1.Size = new System.Drawing.Size(151, 21);
            this.cmbDAC1.TabIndex = 34;
            this.cmbDAC1.SelectedIndexChanged += new System.EventHandler(this.cmbDAC1_SelectedIndexChanged);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(4, 65);
            this.label18.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(39, 13);
            this.label18.TabIndex = 33;
            this.label18.Text = "DAC2";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(4, 17);
            this.label17.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(39, 13);
            this.label17.TabIndex = 32;
            this.label17.Text = "DAC1";
            this.label17.Click += new System.EventHandler(this.label17_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.label27);
            this.groupBox6.Controls.Add(this.stopLog);
            this.groupBox6.Controls.Add(this.btnStartLog);
            this.groupBox6.Controls.Add(this.btnRemove);
            this.groupBox6.Controls.Add(this.dataGridView1);
            this.groupBox6.Controls.Add(this.btnAdd);
            this.groupBox6.Controls.Add(this.cmbVariableSelector);
            this.groupBox6.Location = new System.Drawing.Point(553, 148);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(471, 256);
            this.groupBox6.TabIndex = 29;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Variable Monitor";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.Location = new System.Drawing.Point(328, 40);
            this.label27.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(28, 13);
            this.label27.TabIndex = 32;
            this.label27.Text = "Log";
            // 
            // stopLog
            // 
            this.stopLog.Location = new System.Drawing.Point(411, 36);
            this.stopLog.Margin = new System.Windows.Forms.Padding(1);
            this.stopLog.Name = "stopLog";
            this.stopLog.Size = new System.Drawing.Size(42, 21);
            this.stopLog.TabIndex = 42;
            this.stopLog.Text = "stop";
            this.stopLog.UseVisualStyleBackColor = true;
            this.stopLog.Click += new System.EventHandler(this.stopLog_Click);
            // 
            // btnStartLog
            // 
            this.btnStartLog.Location = new System.Drawing.Point(367, 36);
            this.btnStartLog.Margin = new System.Windows.Forms.Padding(1);
            this.btnStartLog.Name = "btnStartLog";
            this.btnStartLog.Size = new System.Drawing.Size(42, 21);
            this.btnStartLog.TabIndex = 41;
            this.btnStartLog.Text = "start ";
            this.btnStartLog.UseVisualStyleBackColor = true;
            this.btnStartLog.Click += new System.EventHandler(this.btnStartLog_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(232, 34);
            this.btnRemove.Margin = new System.Windows.Forms.Padding(1);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(68, 21);
            this.btnRemove.TabIndex = 40;
            this.btnRemove.Text = "remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.add_to_plot});
            this.dataGridView1.GridColor = System.Drawing.SystemColors.ActiveBorder;
            this.dataGridView1.Location = new System.Drawing.Point(7, 67);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(446, 175);
            this.dataGridView1.TabIndex = 39;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Variable";
            this.Column1.Name = "Column1";
            this.Column1.Width = 150;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Value";
            this.Column2.Name = "Column2";
            this.Column2.Width = 150;
            // 
            // add_to_plot
            // 
            this.add_to_plot.HeaderText = "add to plot";
            this.add_to_plot.Name = "add_to_plot";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(175, 34);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(1);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(42, 21);
            this.btnAdd.TabIndex = 38;
            this.btnAdd.Text = "add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // cmbVariableSelector
            // 
            this.cmbVariableSelector.FormattingEnabled = true;
            this.cmbVariableSelector.Location = new System.Drawing.Point(7, 34);
            this.cmbVariableSelector.Name = "cmbVariableSelector";
            this.cmbVariableSelector.Size = new System.Drawing.Size(151, 21);
            this.cmbVariableSelector.TabIndex = 38;
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.label29);
            this.groupBox8.Controls.Add(this.label28);
            this.groupBox8.Controls.Add(this.btnSetPhi);
            this.groupBox8.Controls.Add(this.txtActPhase);
            this.groupBox8.Controls.Add(this.txtSetPhi);
            this.groupBox8.Controls.Add(this.btnSetMaxAmp);
            this.groupBox8.Controls.Add(this.txtActMaxAmp);
            this.groupBox8.Controls.Add(this.txtSetMaxAmp);
            this.groupBox8.Location = new System.Drawing.Point(555, 410);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(468, 116);
            this.groupBox8.TabIndex = 31;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Set AP for Coils";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(15, 73);
            this.label29.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(113, 13);
            this.label29.TabIndex = 41;
            this.label29.Text = "Phase Phi (0-360°)";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(15, 23);
            this.label28.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(111, 13);
            this.label28.TabIndex = 40;
            this.label28.Text = "Max Amplitude 0-1";
            // 
            // btnSetPhi
            // 
            this.btnSetPhi.Location = new System.Drawing.Point(202, 89);
            this.btnSetPhi.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetPhi.Name = "btnSetPhi";
            this.btnSetPhi.Size = new System.Drawing.Size(42, 21);
            this.btnSetPhi.TabIndex = 40;
            this.btnSetPhi.Text = "set";
            this.btnSetPhi.UseVisualStyleBackColor = true;
            this.btnSetPhi.Click += new System.EventHandler(this.btnSetPhi_Click);
            // 
            // txtActPhase
            // 
            this.txtActPhase.Location = new System.Drawing.Point(282, 89);
            this.txtActPhase.Name = "txtActPhase";
            this.txtActPhase.Size = new System.Drawing.Size(95, 20);
            this.txtActPhase.TabIndex = 39;
            // 
            // txtSetPhi
            // 
            this.txtSetPhi.Location = new System.Drawing.Point(18, 89);
            this.txtSetPhi.Name = "txtSetPhi";
            this.txtSetPhi.Size = new System.Drawing.Size(152, 20);
            this.txtSetPhi.TabIndex = 38;
            // 
            // btnSetMaxAmp
            // 
            this.btnSetMaxAmp.Location = new System.Drawing.Point(202, 38);
            this.btnSetMaxAmp.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetMaxAmp.Name = "btnSetMaxAmp";
            this.btnSetMaxAmp.Size = new System.Drawing.Size(42, 21);
            this.btnSetMaxAmp.TabIndex = 37;
            this.btnSetMaxAmp.Text = "set";
            this.btnSetMaxAmp.UseVisualStyleBackColor = true;
            this.btnSetMaxAmp.Click += new System.EventHandler(this.btnSetMaxAmp_Click);
            // 
            // txtActMaxAmp
            // 
            this.txtActMaxAmp.Location = new System.Drawing.Point(282, 39);
            this.txtActMaxAmp.Name = "txtActMaxAmp";
            this.txtActMaxAmp.Size = new System.Drawing.Size(95, 20);
            this.txtActMaxAmp.TabIndex = 1;
            // 
            // txtSetMaxAmp
            // 
            this.txtSetMaxAmp.Location = new System.Drawing.Point(18, 39);
            this.txtSetMaxAmp.Name = "txtSetMaxAmp";
            this.txtSetMaxAmp.Size = new System.Drawing.Size(152, 20);
            this.txtSetMaxAmp.TabIndex = 0;
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.ckdSweepMaxAmp);
            this.groupBox9.Controls.Add(this.progressBar2);
            this.groupBox9.Controls.Add(this.txtResolutionDeg);
            this.groupBox9.Controls.Add(this.label33);
            this.groupBox9.Controls.Add(this.cmbVisaResource);
            this.groupBox9.Controls.Add(this.label31);
            this.groupBox9.Controls.Add(this.txtMaxAmpSweep);
            this.groupBox9.Controls.Add(this.label30);
            this.groupBox9.Controls.Add(this.btnSweep);
            this.groupBox9.Location = new System.Drawing.Point(12, 532);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(1337, 56);
            this.groupBox9.TabIndex = 32;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Sweep";
            this.groupBox9.Enter += new System.EventHandler(this.groupBox9_Enter);
            // 
            // ckdSweepMaxAmp
            // 
            this.ckdSweepMaxAmp.AutoSize = true;
            this.ckdSweepMaxAmp.Location = new System.Drawing.Point(817, 25);
            this.ckdSweepMaxAmp.Name = "ckdSweepMaxAmp";
            this.ckdSweepMaxAmp.Size = new System.Drawing.Size(102, 17);
            this.ckdSweepMaxAmp.TabIndex = 50;
            this.ckdSweepMaxAmp.Text = "sweep max amp";
            this.ckdSweepMaxAmp.UseVisualStyleBackColor = true;
            // 
            // progressBar2
            // 
            this.progressBar2.Location = new System.Drawing.Point(1047, 17);
            this.progressBar2.Margin = new System.Windows.Forms.Padding(1);
            this.progressBar2.Name = "progressBar2";
            this.progressBar2.Size = new System.Drawing.Size(144, 31);
            this.progressBar2.TabIndex = 49;
            // 
            // txtResolutionDeg
            // 
            this.txtResolutionDeg.Location = new System.Drawing.Point(716, 24);
            this.txtResolutionDeg.Name = "txtResolutionDeg";
            this.txtResolutionDeg.Size = new System.Drawing.Size(78, 20);
            this.txtResolutionDeg.TabIndex = 48;
            this.txtResolutionDeg.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(620, 27);
            this.label33.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(86, 13);
            this.label33.TabIndex = 47;
            this.label33.Text = "deg resolution [°]";
            // 
            // cmbVisaResource
            // 
            this.cmbVisaResource.FormattingEnabled = true;
            this.cmbVisaResource.Location = new System.Drawing.Point(113, 22);
            this.cmbVisaResource.Margin = new System.Windows.Forms.Padding(1);
            this.cmbVisaResource.Name = "cmbVisaResource";
            this.cmbVisaResource.Size = new System.Drawing.Size(333, 21);
            this.cmbVisaResource.TabIndex = 44;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(461, 26);
            this.label31.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(49, 13);
            this.label31.TabIndex = 43;
            this.label31.Text = "max amp";
            this.label31.Click += new System.EventHandler(this.label31_Click);
            // 
            // txtMaxAmpSweep
            // 
            this.txtMaxAmpSweep.Location = new System.Drawing.Point(525, 24);
            this.txtMaxAmpSweep.Name = "txtMaxAmpSweep";
            this.txtMaxAmpSweep.Size = new System.Drawing.Size(78, 20);
            this.txtMaxAmpSweep.TabIndex = 42;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(18, 26);
            this.label30.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(80, 13);
            this.label30.TabIndex = 33;
            this.label30.Text = "VISA Resource";
            // 
            // btnSweep
            // 
            this.btnSweep.Location = new System.Drawing.Point(927, 17);
            this.btnSweep.Name = "btnSweep";
            this.btnSweep.Size = new System.Drawing.Size(106, 32);
            this.btnSweep.TabIndex = 33;
            this.btnSweep.Text = "sweep";
            this.btnSweep.UseVisualStyleBackColor = true;
            this.btnSweep.Click += new System.EventHandler(this.btnSweep_Click);
            // 
            // tabPosControl
            // 
            this.tabPosControl.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tabPosControl.Controls.Add(this.tabPage1);
            this.tabPosControl.Controls.Add(this.tabPage2);
            this.tabPosControl.Controls.Add(this.tabPage3);
            this.tabPosControl.Controls.Add(this.tabPage4);
            this.tabPosControl.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.tabPosControl.Location = new System.Drawing.Point(1041, 15);
            this.tabPosControl.Name = "tabPosControl";
            this.tabPosControl.SelectedIndex = 0;
            this.tabPosControl.Size = new System.Drawing.Size(316, 263);
            this.tabPosControl.TabIndex = 33;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox7);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(308, 234);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Stepper";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox7
            // 
            this.groupBox7.BackColor = System.Drawing.Color.Transparent;
            this.groupBox7.Controls.Add(this.btnStartStepperManual);
            this.groupBox7.Controls.Add(this.label19);
            this.groupBox7.Controls.Add(this.label20);
            this.groupBox7.Controls.Add(this.txtActStepperVelocity);
            this.groupBox7.Controls.Add(this.btnSetVelocityStepper);
            this.groupBox7.Controls.Add(this.txtStepperVelocity);
            this.groupBox7.Controls.Add(this.label21);
            this.groupBox7.Controls.Add(this.label22);
            this.groupBox7.Controls.Add(this.label23);
            this.groupBox7.Controls.Add(this.label24);
            this.groupBox7.Controls.Add(this.txtActStepperPosition);
            this.groupBox7.Controls.Add(this.txtTargetStepperPosition);
            this.groupBox7.Controls.Add(this.label25);
            this.groupBox7.Controls.Add(this.btnSetStepperTargetPos);
            this.groupBox7.Location = new System.Drawing.Point(6, 13);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(299, 215);
            this.groupBox7.TabIndex = 31;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Stepper Manual Mode";
            // 
            // btnStartStepperManual
            // 
            this.btnStartStepperManual.Location = new System.Drawing.Point(240, 162);
            this.btnStartStepperManual.Margin = new System.Windows.Forms.Padding(1);
            this.btnStartStepperManual.Name = "btnStartStepperManual";
            this.btnStartStepperManual.Size = new System.Drawing.Size(42, 21);
            this.btnStartStepperManual.TabIndex = 28;
            this.btnStartStepperManual.Text = "start";
            this.btnStartStepperManual.UseVisualStyleBackColor = true;
            this.btnStartStepperManual.Click += new System.EventHandler(this.btnStartStepperManual_Click_1);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(15, 104);
            this.label19.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(70, 13);
            this.label19.TabIndex = 27;
            this.label19.Text = "max 60 mm/s";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(6, 85);
            this.label20.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(52, 13);
            this.label20.TabIndex = 26;
            this.label20.Text = "Velocity";
            // 
            // txtActStepperVelocity
            // 
            this.txtActStepperVelocity.Location = new System.Drawing.Point(185, 123);
            this.txtActStepperVelocity.Margin = new System.Windows.Forms.Padding(1);
            this.txtActStepperVelocity.Name = "txtActStepperVelocity";
            this.txtActStepperVelocity.Size = new System.Drawing.Size(95, 20);
            this.txtActStepperVelocity.TabIndex = 25;
            // 
            // btnSetVelocityStepper
            // 
            this.btnSetVelocityStepper.Location = new System.Drawing.Point(121, 122);
            this.btnSetVelocityStepper.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetVelocityStepper.Name = "btnSetVelocityStepper";
            this.btnSetVelocityStepper.Size = new System.Drawing.Size(42, 21);
            this.btnSetVelocityStepper.TabIndex = 24;
            this.btnSetVelocityStepper.Text = "set";
            this.btnSetVelocityStepper.UseVisualStyleBackColor = true;
            this.btnSetVelocityStepper.Click += new System.EventHandler(this.btnSetVelocityStepper_Click_1);
            // 
            // txtStepperVelocity
            // 
            this.txtStepperVelocity.Location = new System.Drawing.Point(9, 122);
            this.txtStepperVelocity.Margin = new System.Windows.Forms.Padding(1);
            this.txtStepperVelocity.Name = "txtStepperVelocity";
            this.txtStepperVelocity.Size = new System.Drawing.Size(95, 20);
            this.txtStepperVelocity.TabIndex = 23;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(83, 2);
            this.label21.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(0, 13);
            this.label21.TabIndex = 17;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(81, 2);
            this.label22.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(0, 13);
            this.label22.TabIndex = 14;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(15, 37);
            this.label23.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(60, 13);
            this.label23.TabIndex = 22;
            this.label23.Text = "-5 bis 5 mm";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(6, 20);
            this.label24.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(141, 13);
            this.label24.TabIndex = 3;
            this.label24.Text = "Target Stepper Position";
            // 
            // txtActStepperPosition
            // 
            this.txtActStepperPosition.Location = new System.Drawing.Point(187, 57);
            this.txtActStepperPosition.Margin = new System.Windows.Forms.Padding(1);
            this.txtActStepperPosition.Name = "txtActStepperPosition";
            this.txtActStepperPosition.Size = new System.Drawing.Size(95, 20);
            this.txtActStepperPosition.TabIndex = 18;
            // 
            // txtTargetStepperPosition
            // 
            this.txtTargetStepperPosition.Location = new System.Drawing.Point(9, 57);
            this.txtTargetStepperPosition.Margin = new System.Windows.Forms.Padding(1);
            this.txtTargetStepperPosition.Name = "txtTargetStepperPosition";
            this.txtTargetStepperPosition.Size = new System.Drawing.Size(95, 20);
            this.txtTargetStepperPosition.TabIndex = 2;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(188, 24);
            this.label25.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(74, 13);
            this.label25.TabIndex = 11;
            this.label25.Text = "Aktueller Wert";
            // 
            // btnSetStepperTargetPos
            // 
            this.btnSetStepperTargetPos.Location = new System.Drawing.Point(121, 57);
            this.btnSetStepperTargetPos.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetStepperTargetPos.Name = "btnSetStepperTargetPos";
            this.btnSetStepperTargetPos.Size = new System.Drawing.Size(42, 21);
            this.btnSetStepperTargetPos.TabIndex = 8;
            this.btnSetStepperTargetPos.Text = "set";
            this.btnSetStepperTargetPos.UseVisualStyleBackColor = true;
            this.btnSetStepperTargetPos.Click += new System.EventHandler(this.btnSetStepperTargetPos_Click_1);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox11);
            this.tabPage2.Controls.Add(this.groupBox10);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(308, 234);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Force Control";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox11
            // 
            this.groupBox11.BackColor = System.Drawing.Color.Transparent;
            this.groupBox11.Controls.Add(this.button1);
            this.groupBox11.Controls.Add(this.label32);
            this.groupBox11.Controls.Add(this.label34);
            this.groupBox11.Controls.Add(this.label40);
            this.groupBox11.Controls.Add(this.label41);
            this.groupBox11.Controls.Add(this.textBox1);
            this.groupBox11.Controls.Add(this.textBox2);
            this.groupBox11.Controls.Add(this.label42);
            this.groupBox11.Controls.Add(this.button2);
            this.groupBox11.Location = new System.Drawing.Point(7, 136);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Size = new System.Drawing.Size(299, 119);
            this.groupBox11.TabIndex = 33;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "Force Control";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(238, 73);
            this.button1.Margin = new System.Windows.Forms.Padding(1);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(42, 21);
            this.button1.TabIndex = 28;
            this.button1.Text = "start";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(83, 2);
            this.label32.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(0, 13);
            this.label32.TabIndex = 17;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(81, 2);
            this.label34.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(0, 13);
            this.label34.TabIndex = 14;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(62, 24);
            this.label40.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(57, 13);
            this.label40.TabIndex = 22;
            this.label40.Text = "-5  to +5 N";
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label41.Location = new System.Drawing.Point(6, 24);
            this.label41.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(41, 13);
            this.label41.TabIndex = 3;
            this.label41.Text = "f_stell";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(185, 42);
            this.textBox1.Margin = new System.Windows.Forms.Padding(1);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(95, 20);
            this.textBox1.TabIndex = 18;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(9, 41);
            this.textBox2.Margin = new System.Windows.Forms.Padding(1);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(95, 20);
            this.textBox2.TabIndex = 2;
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Location = new System.Drawing.Point(188, 24);
            this.label42.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(74, 13);
            this.label42.TabIndex = 11;
            this.label42.Text = "Aktueller Wert";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(119, 41);
            this.button2.Margin = new System.Windows.Forms.Padding(1);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(42, 21);
            this.button2.TabIndex = 8;
            this.button2.Text = "set";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // groupBox10
            // 
            this.groupBox10.BackColor = System.Drawing.Color.Transparent;
            this.groupBox10.Controls.Add(this.button3);
            this.groupBox10.Controls.Add(this.btnStartForceControl);
            this.groupBox10.Controls.Add(this.label35);
            this.groupBox10.Controls.Add(this.label36);
            this.groupBox10.Controls.Add(this.label37);
            this.groupBox10.Controls.Add(this.label38);
            this.groupBox10.Controls.Add(this.txtForceSetAct);
            this.groupBox10.Controls.Add(this.txtForceSet);
            this.groupBox10.Controls.Add(this.label39);
            this.groupBox10.Controls.Add(this.btnForceSet);
            this.groupBox10.Location = new System.Drawing.Point(5, 10);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(299, 119);
            this.groupBox10.TabIndex = 32;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Force Control";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(240, 86);
            this.button3.Margin = new System.Windows.Forms.Padding(1);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(42, 21);
            this.button3.TabIndex = 29;
            this.button3.Text = "stop";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnStartForceControl
            // 
            this.btnStartForceControl.Location = new System.Drawing.Point(193, 86);
            this.btnStartForceControl.Margin = new System.Windows.Forms.Padding(1);
            this.btnStartForceControl.Name = "btnStartForceControl";
            this.btnStartForceControl.Size = new System.Drawing.Size(42, 21);
            this.btnStartForceControl.TabIndex = 28;
            this.btnStartForceControl.Text = "start";
            this.btnStartForceControl.UseVisualStyleBackColor = true;
            this.btnStartForceControl.Click += new System.EventHandler(this.btnStartForceControl_Click);
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(83, 2);
            this.label35.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(0, 13);
            this.label35.TabIndex = 17;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(81, 2);
            this.label36.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(0, 13);
            this.label36.TabIndex = 14;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(15, 37);
            this.label37.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(57, 13);
            this.label37.TabIndex = 22;
            this.label37.Text = "-5  to +5 N";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label38.Location = new System.Drawing.Point(6, 20);
            this.label38.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(80, 13);
            this.label38.TabIndex = 3;
            this.label38.Text = "Target Force";
            // 
            // txtForceSetAct
            // 
            this.txtForceSetAct.Location = new System.Drawing.Point(187, 57);
            this.txtForceSetAct.Margin = new System.Windows.Forms.Padding(1);
            this.txtForceSetAct.Name = "txtForceSetAct";
            this.txtForceSetAct.Size = new System.Drawing.Size(95, 20);
            this.txtForceSetAct.TabIndex = 18;
            // 
            // txtForceSet
            // 
            this.txtForceSet.Location = new System.Drawing.Point(9, 57);
            this.txtForceSet.Margin = new System.Windows.Forms.Padding(1);
            this.txtForceSet.Name = "txtForceSet";
            this.txtForceSet.Size = new System.Drawing.Size(95, 20);
            this.txtForceSet.TabIndex = 2;
            this.txtForceSet.TextChanged += new System.EventHandler(this.txtForceSet_TextChanged);
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(188, 24);
            this.label39.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(74, 13);
            this.label39.TabIndex = 11;
            this.label39.Text = "Aktueller Wert";
            // 
            // btnForceSet
            // 
            this.btnForceSet.Location = new System.Drawing.Point(121, 57);
            this.btnForceSet.Margin = new System.Windows.Forms.Padding(1);
            this.btnForceSet.Name = "btnForceSet";
            this.btnForceSet.Size = new System.Drawing.Size(42, 21);
            this.btnForceSet.TabIndex = 8;
            this.btnForceSet.Text = "set";
            this.btnForceSet.UseVisualStyleBackColor = true;
            this.btnForceSet.Click += new System.EventHandler(this.btnForceSet_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.groupBox12);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(308, 234);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Rel Pos Ctrl";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBox12
            // 
            this.groupBox12.BackColor = System.Drawing.Color.Transparent;
            this.groupBox12.Controls.Add(this.btnStopPosControl);
            this.groupBox12.Controls.Add(this.btnStartPosControl);
            this.groupBox12.Controls.Add(this.label43);
            this.groupBox12.Controls.Add(this.label44);
            this.groupBox12.Controls.Add(this.label45);
            this.groupBox12.Controls.Add(this.label46);
            this.groupBox12.Controls.Add(this.txtSetRelPosAct);
            this.groupBox12.Controls.Add(this.textBox4);
            this.groupBox12.Controls.Add(this.label47);
            this.groupBox12.Controls.Add(this.btnSetRelPosition);
            this.groupBox12.Location = new System.Drawing.Point(6, 9);
            this.groupBox12.Name = "groupBox12";
            this.groupBox12.Size = new System.Drawing.Size(299, 119);
            this.groupBox12.TabIndex = 33;
            this.groupBox12.TabStop = false;
            this.groupBox12.Text = "Rel Position Control";
            // 
            // btnStopPosControl
            // 
            this.btnStopPosControl.Location = new System.Drawing.Point(240, 86);
            this.btnStopPosControl.Margin = new System.Windows.Forms.Padding(1);
            this.btnStopPosControl.Name = "btnStopPosControl";
            this.btnStopPosControl.Size = new System.Drawing.Size(42, 21);
            this.btnStopPosControl.TabIndex = 29;
            this.btnStopPosControl.Text = "stop";
            this.btnStopPosControl.UseVisualStyleBackColor = true;
            this.btnStopPosControl.Click += new System.EventHandler(this.btnStopPosControl_Click);
            // 
            // btnStartPosControl
            // 
            this.btnStartPosControl.Location = new System.Drawing.Point(193, 86);
            this.btnStartPosControl.Margin = new System.Windows.Forms.Padding(1);
            this.btnStartPosControl.Name = "btnStartPosControl";
            this.btnStartPosControl.Size = new System.Drawing.Size(42, 21);
            this.btnStartPosControl.TabIndex = 28;
            this.btnStartPosControl.Text = "start";
            this.btnStartPosControl.UseVisualStyleBackColor = true;
            this.btnStartPosControl.Click += new System.EventHandler(this.btnStartPosControl_Click);
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Location = new System.Drawing.Point(83, 2);
            this.label43.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(0, 13);
            this.label43.TabIndex = 17;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Location = new System.Drawing.Point(81, 2);
            this.label44.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(0, 13);
            this.label44.TabIndex = 14;
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Location = new System.Drawing.Point(15, 37);
            this.label45.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(56, 13);
            this.label45.TabIndex = 22;
            this.label45.Text = "-1 to 1 mm";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label46.Location = new System.Drawing.Point(6, 20);
            this.label46.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(116, 13);
            this.label46.TabIndex = 3;
            this.label46.Text = "Target Rel Position";
            // 
            // txtSetRelPosAct
            // 
            this.txtSetRelPosAct.Location = new System.Drawing.Point(187, 57);
            this.txtSetRelPosAct.Margin = new System.Windows.Forms.Padding(1);
            this.txtSetRelPosAct.Name = "txtSetRelPosAct";
            this.txtSetRelPosAct.Size = new System.Drawing.Size(95, 20);
            this.txtSetRelPosAct.TabIndex = 18;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(9, 57);
            this.textBox4.Margin = new System.Windows.Forms.Padding(1);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(95, 20);
            this.textBox4.TabIndex = 2;
            this.textBox4.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Location = new System.Drawing.Point(188, 24);
            this.label47.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(74, 13);
            this.label47.TabIndex = 11;
            this.label47.Text = "Aktueller Wert";
            // 
            // btnSetRelPosition
            // 
            this.btnSetRelPosition.Location = new System.Drawing.Point(121, 57);
            this.btnSetRelPosition.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetRelPosition.Name = "btnSetRelPosition";
            this.btnSetRelPosition.Size = new System.Drawing.Size(42, 21);
            this.btnSetRelPosition.TabIndex = 8;
            this.btnSetRelPosition.Text = "set";
            this.btnSetRelPosition.UseVisualStyleBackColor = true;
            this.btnSetRelPosition.Click += new System.EventHandler(this.btnSetRelPosition_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.groupBox13);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(308, 234);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "tabPage4";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // groupBox13
            // 
            this.groupBox13.BackColor = System.Drawing.Color.Transparent;
            this.groupBox13.Controls.Add(this.label53);
            this.groupBox13.Controls.Add(this.label51);
            this.groupBox13.Controls.Add(this.label50);
            this.groupBox13.Controls.Add(this.txtKdAct);
            this.groupBox13.Controls.Add(this.btnSetKd);
            this.groupBox13.Controls.Add(this.txtSetKd);
            this.groupBox13.Controls.Add(this.txtKiAct);
            this.groupBox13.Controls.Add(this.btnSetKi);
            this.groupBox13.Controls.Add(this.txtSetKi);
            this.groupBox13.Controls.Add(this.label48);
            this.groupBox13.Controls.Add(this.label49);
            this.groupBox13.Controls.Add(this.txtKpAct);
            this.groupBox13.Controls.Add(this.txtSetKp);
            this.groupBox13.Controls.Add(this.label52);
            this.groupBox13.Controls.Add(this.btnSetKp);
            this.groupBox13.Location = new System.Drawing.Point(5, 6);
            this.groupBox13.Name = "groupBox13";
            this.groupBox13.Size = new System.Drawing.Size(299, 159);
            this.groupBox13.TabIndex = 34;
            this.groupBox13.TabStop = false;
            this.groupBox13.Text = "Control Parameters";
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Location = new System.Drawing.Point(83, 2);
            this.label48.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(0, 13);
            this.label48.TabIndex = 17;
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Location = new System.Drawing.Point(81, 2);
            this.label49.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(0, 13);
            this.label49.TabIndex = 14;
            // 
            // txtKpAct
            // 
            this.txtKpAct.Location = new System.Drawing.Point(193, 49);
            this.txtKpAct.Margin = new System.Windows.Forms.Padding(1);
            this.txtKpAct.Name = "txtKpAct";
            this.txtKpAct.Size = new System.Drawing.Size(95, 20);
            this.txtKpAct.TabIndex = 18;
            this.txtKpAct.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txtSetKp
            // 
            this.txtSetKp.Location = new System.Drawing.Point(9, 46);
            this.txtSetKp.Margin = new System.Windows.Forms.Padding(1);
            this.txtSetKp.Name = "txtSetKp";
            this.txtSetKp.Size = new System.Drawing.Size(95, 20);
            this.txtSetKp.TabIndex = 2;
            this.txtSetKp.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Location = new System.Drawing.Point(204, 24);
            this.label52.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(74, 13);
            this.label52.TabIndex = 11;
            this.label52.Text = "Aktueller Wert";
            // 
            // btnSetKp
            // 
            this.btnSetKp.Location = new System.Drawing.Point(129, 44);
            this.btnSetKp.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetKp.Name = "btnSetKp";
            this.btnSetKp.Size = new System.Drawing.Size(42, 21);
            this.btnSetKp.TabIndex = 8;
            this.btnSetKp.Text = "set";
            this.btnSetKp.UseVisualStyleBackColor = true;
            this.btnSetKp.Click += new System.EventHandler(this.btnSetKp_Click);
            // 
            // txtSetKi
            // 
            this.txtSetKi.Location = new System.Drawing.Point(9, 89);
            this.txtSetKi.Margin = new System.Windows.Forms.Padding(1);
            this.txtSetKi.Name = "txtSetKi";
            this.txtSetKi.Size = new System.Drawing.Size(95, 20);
            this.txtSetKi.TabIndex = 30;
            // 
            // btnSetKi
            // 
            this.btnSetKi.Location = new System.Drawing.Point(129, 90);
            this.btnSetKi.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetKi.Name = "btnSetKi";
            this.btnSetKi.Size = new System.Drawing.Size(42, 21);
            this.btnSetKi.TabIndex = 31;
            this.btnSetKi.Text = "set";
            this.btnSetKi.UseVisualStyleBackColor = true;
            this.btnSetKi.Click += new System.EventHandler(this.btnSetKi_Click);
            // 
            // txtKiAct
            // 
            this.txtKiAct.Location = new System.Drawing.Point(193, 91);
            this.txtKiAct.Margin = new System.Windows.Forms.Padding(1);
            this.txtKiAct.Name = "txtKiAct";
            this.txtKiAct.Size = new System.Drawing.Size(95, 20);
            this.txtKiAct.TabIndex = 32;
            // 
            // txtSetKd
            // 
            this.txtSetKd.Location = new System.Drawing.Point(9, 129);
            this.txtSetKd.Margin = new System.Windows.Forms.Padding(1);
            this.txtSetKd.Name = "txtSetKd";
            this.txtSetKd.Size = new System.Drawing.Size(95, 20);
            this.txtSetKd.TabIndex = 33;
            // 
            // btnSetKd
            // 
            this.btnSetKd.Location = new System.Drawing.Point(129, 128);
            this.btnSetKd.Margin = new System.Windows.Forms.Padding(1);
            this.btnSetKd.Name = "btnSetKd";
            this.btnSetKd.Size = new System.Drawing.Size(42, 21);
            this.btnSetKd.TabIndex = 34;
            this.btnSetKd.Text = "set";
            this.btnSetKd.UseVisualStyleBackColor = true;
            this.btnSetKd.Click += new System.EventHandler(this.btnSetKd_Click);
            // 
            // txtKdAct
            // 
            this.txtKdAct.Location = new System.Drawing.Point(193, 130);
            this.txtKdAct.Margin = new System.Windows.Forms.Padding(1);
            this.txtKdAct.Name = "txtKdAct";
            this.txtKdAct.Size = new System.Drawing.Size(95, 20);
            this.txtKdAct.TabIndex = 35;
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.Location = new System.Drawing.Point(9, 110);
            this.label50.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(20, 13);
            this.label50.TabIndex = 36;
            this.label50.Text = "Kd";
            this.label50.Click += new System.EventHandler(this.label50_Click);
            // 
            // label51
            // 
            this.label51.AutoSize = true;
            this.label51.Location = new System.Drawing.Point(9, 71);
            this.label51.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(16, 13);
            this.label51.TabIndex = 37;
            this.label51.Text = "Ki";
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Location = new System.Drawing.Point(9, 24);
            this.label53.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(16, 13);
            this.label53.TabIndex = 38;
            this.label53.Text = "Ki";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(1369, 592);
            this.Controls.Add(this.tabPosControl);
            this.Controls.Add(this.groupBox9);
            this.Controls.Add(this.groupBox8);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.asdf);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.lblActualValueFrequ);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(1);
            this.Name = "Form1";
            this.Text = "FOAM_Ventil_Com";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.asdf.ResumeLayout(false);
            this.asdf.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.tabPosControl.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            this.groupBox10.ResumeLayout(false);
            this.groupBox10.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.groupBox12.ResumeLayout(false);
            this.groupBox12.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.groupBox13.ResumeLayout(false);
            this.groupBox13.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbParityBits;
        private System.Windows.Forms.ComboBox cmbStopBits;
        private System.Windows.Forms.ComboBox cmbDataBits;
        private System.Windows.Forms.ComboBox cmbBaudRate;
        private System.Windows.Forms.ComboBox cmbComPort;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnOpen;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnSetPosition;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblActualValueFrequ;
        private System.Windows.Forms.Label lblActualValueDuty;
        private System.Windows.Forms.Label lblActualValueAnalog;
        private System.Windows.Forms.TextBox txtActualValuePosition;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtActStepValue;
        private System.Windows.Forms.Button btnSetStep;
        private System.Windows.Forms.TextBox txtStepSize;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtActPos;
        private System.Windows.Forms.GroupBox asdf;
        private System.Windows.Forms.Button btnGetActPos;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btnDurchsuchen;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.RadioButton rbTrajectory;
        private System.Windows.Forms.RadioButton rbNormalMode;
        private System.Windows.Forms.Button btnStartTrajectory;
        private System.Windows.Forms.Button btnSendTrajectory;
        private System.Windows.Forms.TextBox txtLogMessages;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button btnSetDAC2;
        private System.Windows.Forms.Button btnSetDAC1;
        private System.Windows.Forms.ComboBox cmbDAC1;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ComboBox cmbVariableSelector;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewCheckBoxColumn add_to_plot;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.TextBox txtDAC2Value;
        private System.Windows.Forms.TextBox txtDAC1Value;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Button stopLog;
        private System.Windows.Forms.Button btnStartLog;
        private System.Windows.Forms.ComboBox cmbDAC2;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Button btnSetPhi;
        private System.Windows.Forms.TextBox txtActPhase;
        private System.Windows.Forms.TextBox txtSetPhi;
        private System.Windows.Forms.Button btnSetMaxAmp;
        private System.Windows.Forms.TextBox txtActMaxAmp;
        private System.Windows.Forms.TextBox txtSetMaxAmp;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.Button btnSweep;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.TextBox txtMaxAmpSweep;
        private System.Windows.Forms.ComboBox cmbVisaResource;
        private System.Windows.Forms.TextBox txtResolutionDeg;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.ProgressBar progressBar2;
        private System.Windows.Forms.TabControl tabPosControl;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Button btnStartStepperManual;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtActStepperVelocity;
        private System.Windows.Forms.Button btnSetVelocityStepper;
        private System.Windows.Forms.TextBox txtStepperVelocity;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtActStepperPosition;
        private System.Windows.Forms.TextBox txtTargetStepperPosition;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Button btnSetStepperTargetPos;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.Button btnStartForceControl;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.TextBox txtForceSetAct;
        private System.Windows.Forms.TextBox txtForceSet;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Button btnForceSet;
        private System.Windows.Forms.CheckBox ckdSweepMaxAmp;
        private System.Windows.Forms.GroupBox groupBox11;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.GroupBox groupBox12;
        private System.Windows.Forms.Button btnStopPosControl;
        private System.Windows.Forms.Button btnStartPosControl;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.TextBox txtSetRelPosAct;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Button btnSetRelPosition;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.GroupBox groupBox13;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.TextBox txtKpAct;
        private System.Windows.Forms.TextBox txtSetKp;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.Button btnSetKp;
        private System.Windows.Forms.TextBox txtKdAct;
        private System.Windows.Forms.Button btnSetKd;
        private System.Windows.Forms.TextBox txtSetKd;
        private System.Windows.Forms.TextBox txtKiAct;
        private System.Windows.Forms.Button btnSetKi;
        private System.Windows.Forms.TextBox txtSetKi;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.Label label51;
    }
}


