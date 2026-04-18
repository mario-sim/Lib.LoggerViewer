namespace Lib.LoggerViewer {
    partial class UCViewGrid {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent() {
			this.components = new System.ComponentModel.Container();
			this.splitContainer1 = new System.Windows.Forms.SplitContainer();
			this.p_Main = new System.Windows.Forms.Panel();
			this.gc_Grid = new DevExpress.XtraGrid.GridControl();
			this.tLoggerListBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.gc_View = new DevExpress.XtraGrid.Views.Grid.GridView();
			this.colTime = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colSequenceID = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colLevel = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colDomain = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colMachineName = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colProcessID = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colProcessName = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colProcessTime = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colThreadID = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colThreadName = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colActor = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colAction = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colMessage = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colCallSite = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colCallSiteFileName = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colCallSiteLineNumber = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colStackTrace = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colException = new DevExpress.XtraGrid.Columns.GridColumn();
			this.p_Top = new System.Windows.Forms.Panel();
			this.bt_Save = new System.Windows.Forms.Button();
			this.l_LastTime = new System.Windows.Forms.Label();
			this.bt_Refresh = new System.Windows.Forms.Button();
			this.ts_Gap = new DevExpress.XtraEditors.TimeSpanEdit();
			this.de_TimePoint = new DevExpress.XtraEditors.DateEdit();
			this.cb_TimeFilterType = new DevExpress.XtraEditors.ComboBoxEdit();
			this.se_Count = new DevExpress.XtraEditors.SpinEdit();
			this.memoEdit1 = new DevExpress.XtraEditors.MemoEdit();
			this.dlg_SaveFile = new System.Windows.Forms.SaveFileDialog();
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.p_Main.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.gc_Grid)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.tLoggerListBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gc_View)).BeginInit();
			this.p_Top.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.ts_Gap.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.de_TimePoint.Properties.CalendarTimeProperties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.de_TimePoint.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.cb_TimeFilterType.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.se_Count.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.memoEdit1.Properties)).BeginInit();
			this.SuspendLayout();
			// 
			// splitContainer1
			// 
			this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
			// 
			// splitContainer1.Panel1
			// 
			this.splitContainer1.Panel1.Controls.Add(this.p_Main);
			this.splitContainer1.Panel1.Controls.Add(this.p_Top);
			// 
			// splitContainer1.Panel2
			// 
			this.splitContainer1.Panel2.Controls.Add(this.memoEdit1);
			this.splitContainer1.Size = new System.Drawing.Size(992, 573);
			this.splitContainer1.SplitterDistance = 467;
			this.splitContainer1.TabIndex = 3;
			// 
			// p_Main
			// 
			this.p_Main.Controls.Add(this.gc_Grid);
			this.p_Main.Dock = System.Windows.Forms.DockStyle.Fill;
			this.p_Main.Location = new System.Drawing.Point(0, 47);
			this.p_Main.Name = "p_Main";
			this.p_Main.Size = new System.Drawing.Size(992, 420);
			this.p_Main.TabIndex = 15;
			// 
			// gc_Grid
			// 
			this.gc_Grid.DataSource = this.tLoggerListBindingSource;
			this.gc_Grid.Dock = System.Windows.Forms.DockStyle.Fill;
			this.gc_Grid.Location = new System.Drawing.Point(0, 0);
			this.gc_Grid.MainView = this.gc_View;
			this.gc_Grid.Name = "gc_Grid";
			this.gc_Grid.Size = new System.Drawing.Size(992, 420);
			this.gc_Grid.TabIndex = 0;
			this.gc_Grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gc_View});
			// 
			// gc_View
			// 
			this.gc_View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colTime,
            this.colSequenceID,
            this.colLevel,
            this.colDomain,
            this.colMachineName,
            this.colProcessID,
            this.colProcessName,
            this.colProcessTime,
            this.colThreadID,
            this.colThreadName,
            this.colActor,
            this.colAction,
            this.colMessage,
            this.colCallSite,
            this.colCallSiteFileName,
            this.colCallSiteLineNumber,
            this.colStackTrace,
            this.colException});
			this.gc_View.GridControl = this.gc_Grid;
			this.gc_View.Name = "gc_View";
			this.gc_View.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.PrivGcViewFocusedRowChanged);
			this.gc_View.FocusedColumnChanged += new DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventHandler(this.PrivGcViewFocusedColumnChanged);
			// 
			// colTime
			// 
			this.colTime.Caption = "Время";
			this.colTime.DisplayFormat.FormatString = "yyyy-MM-dd HH:mm:ss.ffff";
			this.colTime.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
			this.colTime.FieldName = "Time";
			this.colTime.Name = "colTime";
			this.colTime.OptionsColumn.AllowEdit = false;
			this.colTime.OptionsFilter.ImmediateUpdateAutoFilter = false;
			this.colTime.Visible = true;
			this.colTime.VisibleIndex = 0;
			this.colTime.Width = 165;
			// 
			// colSequenceID
			// 
			this.colSequenceID.FieldName = "SequenceID";
			this.colSequenceID.Name = "colSequenceID";
			this.colSequenceID.OptionsColumn.AllowEdit = false;
			this.colSequenceID.Visible = true;
			this.colSequenceID.VisibleIndex = 1;
			// 
			// colLevel
			// 
			this.colLevel.FieldName = "Level";
			this.colLevel.Name = "colLevel";
			this.colLevel.OptionsColumn.AllowEdit = false;
			this.colLevel.OptionsFilter.ImmediateUpdateAutoFilter = false;
			this.colLevel.Visible = true;
			this.colLevel.VisibleIndex = 2;
			this.colLevel.Width = 72;
			// 
			// colDomain
			// 
			this.colDomain.FieldName = "Domain";
			this.colDomain.Name = "colDomain";
			this.colDomain.OptionsColumn.AllowEdit = false;
			this.colDomain.OptionsFilter.ImmediateUpdateAutoFilter = false;
			this.colDomain.Visible = true;
			this.colDomain.VisibleIndex = 3;
			this.colDomain.Width = 72;
			// 
			// colMachineName
			// 
			this.colMachineName.FieldName = "MachineName";
			this.colMachineName.Name = "colMachineName";
			this.colMachineName.OptionsColumn.AllowEdit = false;
			this.colMachineName.OptionsFilter.ImmediateUpdateAutoFilter = false;
			this.colMachineName.Visible = true;
			this.colMachineName.VisibleIndex = 4;
			this.colMachineName.Width = 72;
			// 
			// colProcessID
			// 
			this.colProcessID.FieldName = "ProcessID";
			this.colProcessID.Name = "colProcessID";
			this.colProcessID.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
			this.colProcessID.Visible = true;
			this.colProcessID.VisibleIndex = 5;
			// 
			// colProcessName
			// 
			this.colProcessName.FieldName = "ProcessName";
			this.colProcessName.Name = "colProcessName";
			this.colProcessName.OptionsColumn.AllowEdit = false;
			this.colProcessName.OptionsFilter.ImmediateUpdateAutoFilter = false;
			this.colProcessName.Visible = true;
			this.colProcessName.VisibleIndex = 6;
			this.colProcessName.Width = 72;
			// 
			// colProcessTime
			// 
			this.colProcessTime.DisplayFormat.FormatString = "yyyy-MM-dd HH:mm:ss.ffff";
			this.colProcessTime.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
			this.colProcessTime.FieldName = "ProcessTime";
			this.colProcessTime.Name = "colProcessTime";
			this.colProcessTime.OptionsColumn.AllowEdit = false;
			this.colProcessTime.OptionsFilter.ImmediateUpdateAutoFilter = false;
			this.colProcessTime.Visible = true;
			this.colProcessTime.VisibleIndex = 7;
			this.colProcessTime.Width = 72;
			// 
			// colThreadID
			// 
			this.colThreadID.FieldName = "ThreadID";
			this.colThreadID.Name = "colThreadID";
			this.colThreadID.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
			this.colThreadID.Visible = true;
			this.colThreadID.VisibleIndex = 8;
			// 
			// colThreadName
			// 
			this.colThreadName.FieldName = "ThreadName";
			this.colThreadName.Name = "colThreadName";
			this.colThreadName.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
			this.colThreadName.Visible = true;
			this.colThreadName.VisibleIndex = 9;
			// 
			// colActor
			// 
			this.colActor.FieldName = "Actor";
			this.colActor.Name = "colActor";
			this.colActor.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
			this.colActor.Visible = true;
			this.colActor.VisibleIndex = 10;
			// 
			// colAction
			// 
			this.colAction.FieldName = "Action";
			this.colAction.Name = "colAction";
			this.colAction.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
			this.colAction.Visible = true;
			this.colAction.VisibleIndex = 11;
			// 
			// colMessage
			// 
			this.colMessage.FieldName = "Message";
			this.colMessage.Name = "colMessage";
			this.colMessage.OptionsColumn.AllowEdit = false;
			this.colMessage.OptionsFilter.ImmediateUpdateAutoFilter = false;
			this.colMessage.Visible = true;
			this.colMessage.VisibleIndex = 12;
			this.colMessage.Width = 72;
			// 
			// colCallSite
			// 
			this.colCallSite.FieldName = "CallSite";
			this.colCallSite.Name = "colCallSite";
			this.colCallSite.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
			this.colCallSite.Visible = true;
			this.colCallSite.VisibleIndex = 13;
			// 
			// colCallSiteFileName
			// 
			this.colCallSiteFileName.FieldName = "CallSiteFileName";
			this.colCallSiteFileName.Name = "colCallSiteFileName";
			this.colCallSiteFileName.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
			this.colCallSiteFileName.Visible = true;
			this.colCallSiteFileName.VisibleIndex = 14;
			// 
			// colCallSiteLineNumber
			// 
			this.colCallSiteLineNumber.FieldName = "CallSiteLineNumber";
			this.colCallSiteLineNumber.Name = "colCallSiteLineNumber";
			this.colCallSiteLineNumber.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
			this.colCallSiteLineNumber.Visible = true;
			this.colCallSiteLineNumber.VisibleIndex = 15;
			// 
			// colStackTrace
			// 
			this.colStackTrace.FieldName = "StackTrace";
			this.colStackTrace.Name = "colStackTrace";
			this.colStackTrace.OptionsColumn.AllowEdit = false;
			this.colStackTrace.OptionsFilter.ImmediateUpdateAutoFilter = false;
			this.colStackTrace.Visible = true;
			this.colStackTrace.VisibleIndex = 16;
			this.colStackTrace.Width = 72;
			// 
			// colException
			// 
			this.colException.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			this.colException.FieldName = "Exception";
			this.colException.Name = "colException";
			this.colException.OptionsColumn.AllowEdit = false;
			this.colException.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
			this.colException.OptionsFilter.ImmediateUpdateAutoFilter = false;
			this.colException.Visible = true;
			this.colException.VisibleIndex = 17;
			this.colException.Width = 82;
			// 
			// p_Top
			// 
			this.p_Top.Controls.Add(this.bt_Save);
			this.p_Top.Controls.Add(this.l_LastTime);
			this.p_Top.Controls.Add(this.bt_Refresh);
			this.p_Top.Controls.Add(this.ts_Gap);
			this.p_Top.Controls.Add(this.de_TimePoint);
			this.p_Top.Controls.Add(this.cb_TimeFilterType);
			this.p_Top.Controls.Add(this.se_Count);
			this.p_Top.Dock = System.Windows.Forms.DockStyle.Top;
			this.p_Top.Location = new System.Drawing.Point(0, 0);
			this.p_Top.Name = "p_Top";
			this.p_Top.Size = new System.Drawing.Size(992, 47);
			this.p_Top.TabIndex = 14;
			// 
			// bt_Save
			// 
			this.bt_Save.Location = new System.Drawing.Point(435, 18);
			this.bt_Save.Name = "bt_Save";
			this.bt_Save.Size = new System.Drawing.Size(75, 23);
			this.bt_Save.TabIndex = 16;
			this.bt_Save.Text = "Сохранить";
			this.bt_Save.UseVisualStyleBackColor = false;
			this.bt_Save.Click += new System.EventHandler(this.BtSaveClick);
			// 
			// l_LastTime
			// 
			this.l_LastTime.AutoSize = true;
			this.l_LastTime.Location = new System.Drawing.Point(3, 4);
			this.l_LastTime.Name = "l_LastTime";
			this.l_LastTime.Size = new System.Drawing.Size(35, 13);
			this.l_LastTime.TabIndex = 15;
			this.l_LastTime.Text = "label1";
			// 
			// bt_Refresh
			// 
			this.bt_Refresh.Enabled = false;
			this.bt_Refresh.Location = new System.Drawing.Point(354, 18);
			this.bt_Refresh.Name = "bt_Refresh";
			this.bt_Refresh.Size = new System.Drawing.Size(75, 23);
			this.bt_Refresh.TabIndex = 14;
			this.bt_Refresh.Text = "Обновить";
			this.bt_Refresh.UseVisualStyleBackColor = true;
			this.bt_Refresh.Click += new System.EventHandler(this.SelectChanged);
			// 
			// ts_Gap
			// 
			this.ts_Gap.EditValue = System.TimeSpan.Parse("12:00:00");
			this.ts_Gap.Location = new System.Drawing.Point(256, 20);
			this.ts_Gap.Name = "ts_Gap";
			this.ts_Gap.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
			this.ts_Gap.Properties.DisplayFormat.FormatString = "dd.hh:mm";
			this.ts_Gap.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
			this.ts_Gap.Properties.EditFormat.FormatString = "dd.hh:mm";
			this.ts_Gap.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
			this.ts_Gap.Properties.MaskSettings.Set("mask", "dd.hh:mm");
			this.ts_Gap.Properties.MaskSettings.Set("defaultPart", DevExpress.Data.Mask.TimeSpanMaskPart.Hours);
			this.ts_Gap.Size = new System.Drawing.Size(68, 20);
			this.ts_Gap.TabIndex = 9;
			this.ts_Gap.ToolTip = "Интервал просмотра журнала";
			this.ts_Gap.EditValueChanged += new System.EventHandler(this.PrivSelectedGapChanged);
			// 
			// de_TimePoint
			// 
			this.de_TimePoint.EditValue = new System.DateTime(2018, 9, 19, 13, 40, 16, 584);
			this.de_TimePoint.Location = new System.Drawing.Point(109, 20);
			this.de_TimePoint.Name = "de_TimePoint";
			this.de_TimePoint.Properties.AllowClickInactiveDays = false;
			this.de_TimePoint.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
			this.de_TimePoint.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
			this.de_TimePoint.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
			this.de_TimePoint.Properties.CalendarTimeProperties.DisplayFormat.FormatString = "HH:mm dd.MM.yyyy";
			this.de_TimePoint.Properties.CalendarTimeProperties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
			this.de_TimePoint.Properties.CalendarTimeProperties.EditValueChanged += new System.EventHandler(this.PrivSelectedGapChanged);
			this.de_TimePoint.Properties.DisplayFormat.FormatString = "HH:mm dd.MM.yyyy";
			this.de_TimePoint.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
			this.de_TimePoint.Properties.EditFormat.FormatString = "HH:mm dd.MM.yyyy";
			this.de_TimePoint.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
			this.de_TimePoint.Properties.MaskSettings.Set("mask", "HH:mm dd.MM.yyyy");
			this.de_TimePoint.Size = new System.Drawing.Size(127, 20);
			this.de_TimePoint.TabIndex = 11;
			this.de_TimePoint.ToolTip = "Начальный момент времени просмотра журнала";
			this.de_TimePoint.EditValueChanged += new System.EventHandler(this.PrivSelectedGapChanged);
			// 
			// cb_TimeFilterType
			// 
			this.cb_TimeFilterType.EditValue = "От последней";
			this.cb_TimeFilterType.Location = new System.Drawing.Point(3, 20);
			this.cb_TimeFilterType.Name = "cb_TimeFilterType";
			this.cb_TimeFilterType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
			this.cb_TimeFilterType.Properties.Items.AddRange(new object[] {
            "От последней",
            "От заданного"});
			this.cb_TimeFilterType.Size = new System.Drawing.Size(100, 20);
			this.cb_TimeFilterType.TabIndex = 10;
			this.cb_TimeFilterType.SelectedIndexChanged += new System.EventHandler(this.PrivSelectedGapChanged);
			// 
			// se_Count
			// 
			this.se_Count.EditValue = new decimal(new int[] {
            50,
            0,
            0,
            0});
			this.se_Count.Location = new System.Drawing.Point(276, 20);
			this.se_Count.Name = "se_Count";
			this.se_Count.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
			this.se_Count.Properties.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
			this.se_Count.Properties.IsFloatValue = false;
			this.se_Count.Properties.MaskSettings.Set("mask", "N00");
			this.se_Count.Size = new System.Drawing.Size(60, 20);
			this.se_Count.TabIndex = 13;
			this.se_Count.ValueChanged += new System.EventHandler(this.PrivSelectedGapChanged);
			// 
			// memoEdit1
			// 
			this.memoEdit1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.memoEdit1.EditValue = "";
			this.memoEdit1.Location = new System.Drawing.Point(0, 0);
			this.memoEdit1.Name = "memoEdit1";
			this.memoEdit1.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.memoEdit1.Properties.Appearance.Options.UseFont = true;
			this.memoEdit1.Properties.Appearance.Options.UseTextOptions = true;
			this.memoEdit1.Properties.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
			this.memoEdit1.Properties.AppearanceDisabled.Options.UseTextOptions = true;
			this.memoEdit1.Properties.AppearanceDisabled.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
			this.memoEdit1.Properties.AppearanceFocused.Options.UseTextOptions = true;
			this.memoEdit1.Properties.AppearanceFocused.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
			this.memoEdit1.Properties.AppearanceReadOnly.Options.UseTextOptions = true;
			this.memoEdit1.Properties.AppearanceReadOnly.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
			this.memoEdit1.Properties.ReadOnly = true;
			this.memoEdit1.Size = new System.Drawing.Size(992, 102);
			this.memoEdit1.TabIndex = 1;
			// 
			// UCViewGrid
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.splitContainer1);
			this.Name = "UCViewGrid";
			this.Size = new System.Drawing.Size(992, 573);
			this.Load += new System.EventHandler(this.UCViewGrid_Load);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.p_Main.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.gc_Grid)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.tLoggerListBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gc_View)).EndInit();
			this.p_Top.ResumeLayout(false);
			this.p_Top.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.ts_Gap.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.de_TimePoint.Properties.CalendarTimeProperties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.de_TimePoint.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.cb_TimeFilterType.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.se_Count.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.memoEdit1.Properties)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private DevExpress.XtraGrid.GridControl gc_Grid;
        private DevExpress.XtraGrid.Views.Grid.GridView gc_View;
        public DevExpress.XtraGrid.Columns.GridColumn colTime;
        public DevExpress.XtraGrid.Columns.GridColumn colSequenceID;
        public DevExpress.XtraGrid.Columns.GridColumn colLevel;
        public DevExpress.XtraGrid.Columns.GridColumn colDomain;
        public DevExpress.XtraGrid.Columns.GridColumn colMachineName;
        public DevExpress.XtraGrid.Columns.GridColumn colProcessID;
        public DevExpress.XtraGrid.Columns.GridColumn colProcessName;
        public DevExpress.XtraGrid.Columns.GridColumn colProcessTime;
        public DevExpress.XtraGrid.Columns.GridColumn colThreadID;
        public DevExpress.XtraGrid.Columns.GridColumn colThreadName;
        public DevExpress.XtraGrid.Columns.GridColumn colActor;
        public DevExpress.XtraGrid.Columns.GridColumn colAction;
        public DevExpress.XtraGrid.Columns.GridColumn colMessage;
        public DevExpress.XtraGrid.Columns.GridColumn colCallSite;
        public DevExpress.XtraGrid.Columns.GridColumn colCallSiteFileName;
        public DevExpress.XtraGrid.Columns.GridColumn colCallSiteLineNumber;
        public DevExpress.XtraGrid.Columns.GridColumn colStackTrace;
        public DevExpress.XtraGrid.Columns.GridColumn colException;
        private DevExpress.XtraEditors.MemoEdit memoEdit1;
        private System.Windows.Forms.Panel p_Main;
        private System.Windows.Forms.Button bt_Save;
        public System.Windows.Forms.Label l_LastTime;
        private System.Windows.Forms.Button bt_Refresh;
        private DevExpress.XtraEditors.SpinEdit se_Count;
        private DevExpress.XtraEditors.TimeSpanEdit ts_Gap;
        public DevExpress.XtraEditors.DateEdit de_TimePoint;
        private DevExpress.XtraEditors.ComboBoxEdit cb_TimeFilterType;
        private System.Windows.Forms.SaveFileDialog dlg_SaveFile;
        public System.Windows.Forms.Panel p_Top;
        private System.Windows.Forms.BindingSource tLoggerListBindingSource;
    }
}
