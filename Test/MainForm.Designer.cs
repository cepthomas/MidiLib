

namespace Ephemera.MidiLib.Test
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;


        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            btnLogMidi = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            btnKillMidi = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            btnTimebar = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            btnProperty = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            btnSend = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            btnUnitTest = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            btnGo = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            tvInfo = new Ephemera.NBagOfUis.TextViewer();
            sldMasterVolume = new Ephemera.NBagOfUis.Slider();
            cc1 = new ChannelControl();
            cc2 = new ChannelControl();
            timeBar = new TimeBar();
            timer1 = new System.Windows.Forms.Timer(components);
            chkLoop = new System.Windows.Forms.CheckBox();
            btnRewind = new System.Windows.Forms.Button();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { btnLogMidi, toolStripSeparator2, btnKillMidi, toolStripSeparator4, btnTimebar, toolStripSeparator3, btnProperty, toolStripSeparator5, btnSend, toolStripSeparator6, btnUnitTest, toolStripSeparator1, btnGo, toolStripSeparator7 });
            toolStrip1.Location = new System.Drawing.Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new System.Drawing.Size(741, 27);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnLogMidi
            // 
            btnLogMidi.CheckOnClick = true;
            btnLogMidi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnLogMidi.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnLogMidi.Name = "btnLogMidi";
            btnLogMidi.Size = new System.Drawing.Size(69, 24);
            btnLogMidi.Text = "log midi";
            btnLogMidi.ToolTipText = "Enable logging midi events";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // btnKillMidi
            // 
            btnKillMidi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnKillMidi.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnKillMidi.Name = "btnKillMidi";
            btnKillMidi.Size = new System.Drawing.Size(32, 24);
            btnKillMidi.Text = "kill";
            btnKillMidi.ToolTipText = "Kill all midi channels";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new System.Drawing.Size(6, 27);
            // 
            // btnTimebar
            // 
            btnTimebar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnTimebar.Image = (System.Drawing.Image)resources.GetObject("btnTimebar.Image");
            btnTimebar.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnTimebar.Name = "btnTimebar";
            btnTimebar.Size = new System.Drawing.Size(65, 24);
            btnTimebar.Text = "timebar";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new System.Drawing.Size(6, 27);
            // 
            // btnProperty
            // 
            btnProperty.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnProperty.Image = (System.Drawing.Image)resources.GetObject("btnProperty.Image");
            btnProperty.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnProperty.Name = "btnProperty";
            btnProperty.Size = new System.Drawing.Size(70, 24);
            btnProperty.Text = "property";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new System.Drawing.Size(6, 27);
            // 
            // btnSend
            // 
            btnSend.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnSend.Image = (System.Drawing.Image)resources.GetObject("btnSend.Image");
            btnSend.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnSend.Name = "btnSend";
            btnSend.Size = new System.Drawing.Size(44, 24);
            btnSend.Text = "send";
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            toolStripSeparator6.Size = new System.Drawing.Size(6, 27);
            // 
            // btnUnitTest
            // 
            btnUnitTest.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnUnitTest.Image = (System.Drawing.Image)resources.GetObject("btnUnitTest.Image");
            btnUnitTest.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnUnitTest.Name = "btnUnitTest";
            btnUnitTest.Size = new System.Drawing.Size(38, 24);
            btnUnitTest.Text = "unit";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // btnGo
            // 
            btnGo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnGo.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnGo.Name = "btnGo";
            btnGo.Size = new System.Drawing.Size(35, 24);
            btnGo.Text = "go!";
            // 
            // toolStripSeparator7
            // 
            toolStripSeparator7.Name = "toolStripSeparator7";
            toolStripSeparator7.Size = new System.Drawing.Size(6, 27);
            // 
            // tvInfo
            // 
            tvInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            tvInfo.Location = new System.Drawing.Point(8, 192);
            tvInfo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            tvInfo.MatchUseBackground = true;
            tvInfo.MaxText = 10000;
            tvInfo.Name = "tvInfo";
            tvInfo.Prompt = "";
            tvInfo.Size = new System.Drawing.Size(721, 424);
            tvInfo.TabIndex = 58;
            tvInfo.WordWrap = true;
            // 
            // sldMasterVolume
            // 
            sldMasterVolume.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            sldMasterVolume.DrawColor = System.Drawing.Color.White;
            sldMasterVolume.Label = "";
            sldMasterVolume.Location = new System.Drawing.Point(8, 40);
            sldMasterVolume.Maximum = 10D;
            sldMasterVolume.Minimum = 0D;
            sldMasterVolume.Name = "sldMasterVolume";
            sldMasterVolume.Orientation = System.Windows.Forms.Orientation.Horizontal;
            sldMasterVolume.Resolution = 0.1D;
            sldMasterVolume.Size = new System.Drawing.Size(138, 50);
            sldMasterVolume.TabIndex = 99;
            // 
            // cc1
            // 
            cc1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cc1.DrawColor = System.Drawing.Color.White;
            cc1.Location = new System.Drawing.Point(6, 106);
            cc1.Name = "cc1";
            cc1.SelectedColor = System.Drawing.Color.LightPink;
            cc1.Size = new System.Drawing.Size(106, 65);
            cc1.TabIndex = 105;
            // 
            // cc2
            // 
            cc2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cc2.DrawColor = System.Drawing.Color.White;
            cc2.Location = new System.Drawing.Point(134, 106);
            cc2.Name = "cc2";
            cc2.SelectedColor = System.Drawing.Color.LightPink;
            cc2.Size = new System.Drawing.Size(106, 65);
            cc2.TabIndex = 106;
            // 
            // timeBar
            // 
            timeBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            timeBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            timeBar.Location = new System.Drawing.Point(208, 40);
            timeBar.Name = "timeBar";
            timeBar.Size = new System.Drawing.Size(522, 47);
            timeBar.TabIndex = 110;
            // 
            // chkLoop
            // 
            chkLoop.Appearance = System.Windows.Forms.Appearance.Button;
            chkLoop.Location = new System.Drawing.Point(152, 38);
            chkLoop.Name = "chkLoop";
            chkLoop.Size = new System.Drawing.Size(50, 27);
            chkLoop.TabIndex = 111;
            chkLoop.Text = "loop";
            chkLoop.UseVisualStyleBackColor = true;
            // 
            // btnRewind
            // 
            btnRewind.Location = new System.Drawing.Point(152, 64);
            btnRewind.Name = "btnRewind";
            btnRewind.Size = new System.Drawing.Size(50, 27);
            btnRewind.TabIndex = 112;
            btnRewind.Text = "<=";
            btnRewind.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(741, 624);
            Controls.Add(btnRewind);
            Controls.Add(chkLoop);
            Controls.Add(timeBar);
            Controls.Add(cc1);
            Controls.Add(cc2);
            Controls.Add(sldMasterVolume);
            Controls.Add(tvInfo);
            Controls.Add(toolStrip1);
            Location = new System.Drawing.Point(300, 50);
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            Text = "Midi Lib Test";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private NBagOfUis.Slider sldMasterVolume;
        private NBagOfUis.TextViewer tvInfo;
        private System.Windows.Forms.ToolStripButton btnLogMidi;
        private System.Windows.Forms.ToolStripButton btnKillMidi;
        private ChannelControl cc1;
        private ChannelControl cc2;
        private TimeBar timeBar;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.CheckBox chkLoop;
        private System.Windows.Forms.Button btnRewind;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnGo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton btnTimebar;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton btnProperty;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton btnSend;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripButton btnUnitTest;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
    }
}

