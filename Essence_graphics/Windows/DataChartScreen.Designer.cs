using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ZedGraph;

namespace Essence_graphics.Windows
{
    partial class DataChartScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        //private System.ComponentModel.IContainer components = null;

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


        private void plotToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            zg.BringToFront();
        }

        private void tableToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            zg.SendToBack();
        }

    }
}