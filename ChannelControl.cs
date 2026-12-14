using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using Ephemera.NBagOfTricks;
using Ephemera.NBagOfUis;


namespace Ephemera.MidiLib
{
    #region Types
    /// <summary>Channel playing.</summary>
    public enum ChannelState { Normal, Solo, Mute }
    #endregion

    [DesignTimeVisible(true)]
    public partial class ChannelControl : UserControl
    {
        #region Fields
        // The UI controls.
        readonly Container components = new();
        readonly Label lblInfo = new();
        readonly Slider sldVolume = new();
        readonly Label lblSolo = new();
        readonly Label lblMute = new();
        readonly Pan panChannel = new();
        ToolTip toolTip = new();
        readonly Color _bgo = DefaultBackColor;
        #endregion

        #region Events
        /// <summary>Notify host of UI changes.</summary>
        public class StateChangeEventArgs : EventArgs { }
        public event EventHandler<StateChangeEventArgs>? StateChange;

        /// <summary>Notify host of UI changes.</summary>
        public class SelectChangeEventArgs : EventArgs { public bool MultiSelect { get; set; } = false; }
        public event EventHandler<SelectChangeEventArgs>? SelectChange;

        /// <summary>Notify host of UI changes.</summary>
        public class InfoClickEventArgs : EventArgs { }
        public event EventHandler<InfoClickEventArgs>? InfoClick;
        #endregion

        #region Properties
        /// <summary>Main info for user.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Browsable(false)]
        public string Info1
        {
            set { lblInfo.Text = value; }
        }

        /// <summary>Extra text for tooltip.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Browsable(false)]
        public string Info2
        {
            set { toolTip.SetToolTip(lblInfo, value); }
        }

        /// <summary>Drawing the active elements of a control.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Color DrawColor
        {
            set
            {
                sldVolume.DrawColor = value;
                panChannel.DrawColor = value;
            }
            get
            {
                return sldVolume.DrawColor;
            }
        }

        /// <summary>Drawing the control when selected.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Color SelectedColor { get; set; } = Color.LightPink;

        /// <summary>For muting/soloing.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        //[EditorBrowsable(EditorBrowsableState.Never)]
        [Browsable(false)]
        public ChannelState State { get; set; }

        /// <summary>Current volume.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Browsable(false)]
        public double Volume
        {
            get { return sldVolume.Value; }
            set { sldVolume.Value = value; }
        }

        /// <summary>Control is selected</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; BackColor = _selected ? SelectedColor : DefaultBackColor; }
        }
        bool _selected = false;
        #endregion

        #region Lifecycle
        /// <summary>
        /// Normal constructor.
        /// </summary>
        public ChannelControl()
        {
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        }

        /// <summary>
        /// Layout UI. Properties are valid now.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnLoad(EventArgs e)
        {
            SuspendLayout();

            // Create the controls per the config.
            const int HT1 = 24; // first row
            const int HT2 = 30; // second row
            const int SM_SZ = 14;
            const int PAD = 4;

            // Volume slider.
            sldVolume.Minimum = 0.0;
            sldVolume.Maximum = MidiLibDefs.MAX_VOLUME;
            sldVolume.Resolution = MidiLibDefs.RES_VOLUME;
            sldVolume.BorderStyle = BorderStyle.FixedSingle;
            sldVolume.Orientation = Orientation.Horizontal;
            sldVolume.Location = new(PAD, PAD + HT1);
            sldVolume.Size = new(80, HT2);
            sldVolume.Label = "volume";
            sldVolume.BackColor = _bgo;
            sldVolume.ValueChanged += SldVolume_ValueChanged;
            Controls.Add(sldVolume);

            //if (Options.HasFlag(DisplayOptions.SoloMute))
            {
                // Solo/mute checkboxes.
                lblSolo.Location = new(sldVolume.Right + PAD, sldVolume.Top);
                lblSolo.Size = new(SM_SZ, SM_SZ);
                lblSolo.Text = "S";
                lblSolo.BackColor = _bgo;
                lblSolo.Click += SoloMute_Click;
                Controls.Add(lblSolo);

                lblMute.Location = new(lblSolo.Left, lblSolo.Bottom + 2);
                lblMute.Size = new(SM_SZ, SM_SZ);
                lblMute.Text = "M";
                lblMute.BackColor = _bgo;
                lblMute.Click += SoloMute_Click;
                Controls.Add(lblMute);
            }

            // Info textbox.
            lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblInfo.BorderStyle = BorderStyle.FixedSingle;
            lblInfo.AutoEllipsis = true;
            lblInfo.Location = new(PAD, PAD);
            lblInfo.Size = new(lblSolo.Right - PAD, HT1 - PAD);
            lblInfo.BackColor = _bgo;
            lblInfo.Click += ChannelInfo_Click;
            Controls.Add(lblInfo);

            // Finalize the control.
            Size = new Size(lblInfo.Right + PAD, sldVolume.Bottom + PAD);
            ResumeLayout(false);
            PerformLayout();
            toolTip.InitialDelay = 100;
            toolTip = new(components);

            base.OnLoad(e);
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                components = null;
            }
            base.Dispose(disposing);
        }
        #endregion

        #region Handlers for user selections
        /// <summary>User clicked info box. Maybe the host would like to do something.</summary>
        void ChannelInfo_Click(object? sender, EventArgs e)
        {
            InfoClick?.Invoke(this, new());
        }

        /// <summary>User changed volume. Usually not needed by host.</summary>
        void SldVolume_ValueChanged(object? sender, EventArgs e)
        {
        }

        /// <summary>Handles solo and mute.</summary>
        void SoloMute_Click(object? sender, EventArgs e)
        {
            var lbl = sender as Label;

            // Figure out state.
            if (lbl == lblSolo)
            {
                if (lblSolo.BackColor == DrawColor) // on
                {
                    State = ChannelState.Normal;
                    lblSolo.BackColor = BackColor;
                }
                else // off
                {
                    State = ChannelState.Solo;
                    lblSolo.BackColor = DrawColor;
                    lblMute.BackColor = BackColor;
                }
            }
            else if (lbl == lblMute)
            {
                if (lblMute.BackColor == DrawColor) // on
                {
                    State = ChannelState.Normal;
                    lblMute.BackColor = BackColor;
                }
                else // off
                {
                    State = ChannelState.Mute;
                    lblMute.BackColor = DrawColor;
                    lblSolo.BackColor = BackColor;
                }
            }
            else
            {
                throw new MidiLibException($"Unknown label {lbl}");
            }

            // Notify host.
            StateChange?.Invoke(this, new());
        }

        /// <summary>
        /// User item selection(s).
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseClick(MouseEventArgs e)
        {
            // Debug.WriteLine($"OnMouseClick {_ctrl}");

            if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
            {
                // Multiselect
                Selected = !Selected;
                SelectChange?.Invoke(this, new() { MultiSelect = true });
            }
            else
            {
                // Single select
                Selected = !Selected;
                SelectChange?.Invoke(this, new() { MultiSelect = false });
            }

            base.OnMouseClick(e);
        }
        // protected override void OnMouseEnter(EventArgs e)
        // protected override void OnMouseLeave(EventArgs e)
        // protected override void OnMouseDown(MouseEventArgs e)
        // protected override void OnMouseUp(MouseEventArgs e)
        #endregion

        #region Misc
        /// <summary>Read me.</summary>
        public override string ToString()
        {
            return lblInfo.Text;
        }
        #endregion
    }
}
