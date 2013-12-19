using JC2_MP_Remote_Administrator.View.Control;

namespace JC2_MP_Remote_Administrator.View
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.stsMain = new System.Windows.Forms.StatusStrip();
            this.lblConnectionStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabChatPlayers = new System.Windows.Forms.TabPage();
            this.tblChatPlayers = new System.Windows.Forms.TableLayoutPanel();
            this.txtChat = new System.Windows.Forms.TextBox();
            this.splitPlayersChat = new System.Windows.Forms.Splitter();
            this.mnuMain = new System.Windows.Forms.MenuStrip();
            this.rtbChat = new JC2_MP_Remote_Administrator.View.Control.ChatBox();
            this.lstPlayers = new JC2_MP_Remote_Administrator.View.Control.PlayerList();
            this.clmID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.stsMain.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabChatPlayers.SuspendLayout();
            this.tblChatPlayers.SuspendLayout();
            this.SuspendLayout();
            // 
            // stsMain
            // 
            this.stsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblConnectionStatus});
            this.stsMain.Location = new System.Drawing.Point(0, 319);
            this.stsMain.Name = "stsMain";
            this.stsMain.Size = new System.Drawing.Size(633, 22);
            this.stsMain.TabIndex = 4;
            this.stsMain.Text = "statusStrip1";
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(37, 17);
            this.lblConnectionStatus.Text = "Ping: ";
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabChatPlayers);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 24);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(633, 295);
            this.tabMain.TabIndex = 1;
            // 
            // tabChatPlayers
            // 
            this.tabChatPlayers.Controls.Add(this.tblChatPlayers);
            this.tabChatPlayers.Controls.Add(this.splitPlayersChat);
            this.tabChatPlayers.Controls.Add(this.lstPlayers);
            this.tabChatPlayers.Location = new System.Drawing.Point(4, 22);
            this.tabChatPlayers.Name = "tabChatPlayers";
            this.tabChatPlayers.Padding = new System.Windows.Forms.Padding(3);
            this.tabChatPlayers.Size = new System.Drawing.Size(625, 269);
            this.tabChatPlayers.TabIndex = 0;
            this.tabChatPlayers.Text = "Chat & Players";
            this.tabChatPlayers.UseVisualStyleBackColor = true;
            this.tabChatPlayers.Enter += new System.EventHandler(this.tabChatPlayers_Enter);
            // 
            // tblChatPlayers
            // 
            this.tblChatPlayers.ColumnCount = 1;
            this.tblChatPlayers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblChatPlayers.Controls.Add(this.txtChat, 0, 1);
            this.tblChatPlayers.Controls.Add(this.rtbChat, 0, 0);
            this.tblChatPlayers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblChatPlayers.Location = new System.Drawing.Point(3, 3);
            this.tblChatPlayers.Name = "tblChatPlayers";
            this.tblChatPlayers.RowCount = 2;
            this.tblChatPlayers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblChatPlayers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tblChatPlayers.Size = new System.Drawing.Size(479, 263);
            this.tblChatPlayers.TabIndex = 3;
            // 
            // txtChat
            // 
            this.txtChat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtChat.Location = new System.Drawing.Point(3, 243);
            this.txtChat.Name = "txtChat";
            this.txtChat.Size = new System.Drawing.Size(473, 20);
            this.txtChat.TabIndex = 0;
            this.txtChat.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtChat_KeyPress);
            // 
            // splitPlayersChat
            // 
            this.splitPlayersChat.Dock = System.Windows.Forms.DockStyle.Right;
            this.splitPlayersChat.Location = new System.Drawing.Point(482, 3);
            this.splitPlayersChat.Name = "splitPlayersChat";
            this.splitPlayersChat.Size = new System.Drawing.Size(3, 263);
            this.splitPlayersChat.TabIndex = 1;
            this.splitPlayersChat.TabStop = false;
            // 
            // mnuMain
            // 
            this.mnuMain.Location = new System.Drawing.Point(0, 0);
            this.mnuMain.Name = "mnuMain";
            this.mnuMain.Size = new System.Drawing.Size(633, 24);
            this.mnuMain.TabIndex = 2;
            this.mnuMain.Text = "menuStrip1";
            // 
            // rtbChat
            // 
            this.rtbChat.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.rtbChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbChat.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbChat.Location = new System.Drawing.Point(3, 3);
            this.rtbChat.Name = "rtbChat";
            this.rtbChat.ReadOnly = true;
            this.rtbChat.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbChat.Size = new System.Drawing.Size(473, 234);
            this.rtbChat.TabIndex = 2;
            this.rtbChat.Text = "";
            // 
            // lstPlayers
            // 
            this.lstPlayers.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lstPlayers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmID,
            this.clmName});
            this.lstPlayers.Dock = System.Windows.Forms.DockStyle.Right;
            this.lstPlayers.FullRowSelect = true;
            this.lstPlayers.GridLines = true;
            this.lstPlayers.HoverSelection = true;
            this.lstPlayers.Location = new System.Drawing.Point(485, 3);
            this.lstPlayers.Name = "lstPlayers";
            this.lstPlayers.Size = new System.Drawing.Size(137, 263);
            this.lstPlayers.TabIndex = 1;
            this.lstPlayers.UseCompatibleStateImageBehavior = false;
            this.lstPlayers.View = System.Windows.Forms.View.Details;
            // 
            // clmID
            // 
            this.clmID.Text = "ID";
            this.clmID.Width = 38;
            // 
            // clmName
            // 
            this.clmName.Text = "Name";
            this.clmName.Width = 95;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(633, 341);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.stsMain);
            this.Controls.Add(this.mnuMain);
            this.MainMenuStrip = this.mnuMain;
            this.Name = "frmMain";
            this.Text = "frmMain";
            this.stsMain.ResumeLayout(false);
            this.stsMain.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabChatPlayers.ResumeLayout(false);
            this.tblChatPlayers.ResumeLayout(false);
            this.tblChatPlayers.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip stsMain;
        private System.Windows.Forms.ToolStripStatusLabel lblConnectionStatus;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabChatPlayers;
        private System.Windows.Forms.MenuStrip mnuMain;
        private System.Windows.Forms.TableLayoutPanel tblChatPlayers;
        private System.Windows.Forms.TextBox txtChat;
        public ChatBox rtbChat;
        private System.Windows.Forms.Splitter splitPlayersChat;
        public PlayerList lstPlayers;
        private System.Windows.Forms.ColumnHeader clmID;
        private System.Windows.Forms.ColumnHeader clmName;
    }
}