using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Essence_graphics.Windows
{
    public partial class Sector : Form
    {
        public Sector(CStorage storage)
        {
            InitializeComponent();
            Storage = storage;
        }
        CStorage Storage;
        BackgroundWorker BW_Flux;
        BackgroundWorker BW_Data;

        private void button1_Click(object sender, EventArgs e)
        {
            Storage.MF.reExportAdditionalFilesToolStripMenuItem.Enabled = true;
            Storage.MF.reExportFLUXFileToolStripMenuItem.Enabled = true;
            Storage.MF.caclulateSectorToolStripMenuItem.Enabled = true;
            Storage.MF.loadReloadSectorVectorsToolStripMenuItem.Enabled = true;
            Storage.MF.autoAdaptationToolStripMenuItem.Enabled = true;
            int i1, i2, j1, j2;

            if (int.TryParse(textBox1.Text, out i1) &&
                int.TryParse(textBox2.Text, out j1) &&
                int.TryParse(textBox3.Text, out i2) &&
                int.TryParse(textBox4.Text, out j2))
            {
                textBox1.Text = (Math.Min(i1, i2)).ToString();
                textBox2.Text = (Math.Min(j1, j2)).ToString();
                textBox3.Text = (Math.Max(i1, i2)).ToString();
                textBox4.Text = (Math.Max(j1, j2)).ToString();

                if (i1 < 1 || i1 > Storage.GridInfo.NI || i2 < 1 || i2 > Storage.GridInfo.NI)
                {
                    MessageBox.Show("Out of boundaries.");
                    return;
                }

                Storage.Instruments.SectorExporter.SetupBox(i1 - 1, i2 - 1, j1 - 1, j2 - 1);
                Storage.Instruments.SectorExporter.PassSectorToFile();

                string[] read = File.ReadAllLines(Storage.MF.DataFile.Dir + "\\Essence\\" + Storage.MF.DataFile.root + ".sec");
                if (read[0][read[0].Length - 1] != '\\')
                    read[0] = read[0] + "\\";
                Storage.Instruments.SectorExporter.Sector.name = read[0];
                if (!Directory.Exists(Storage.Instruments.SectorExporter.Sector.name)) Directory.CreateDirectory(Storage.Instruments.SectorExporter.Sector.name);

                Storage.IsInitialized = false;

                textBox1.Visible = false;
                textBox2.Visible = false;
                textBox3.Visible = false;
                textBox4.Visible = false;

                label1.Visible = false;
                label2.Visible = false;
                label3.Visible = false;
                label4.Visible = false;

                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;

                button1.Visible = false;
                button2.Visible = false;
                button3.Visible = false;
                button4.Visible = false;

                Flux.Visible = true;
                Data.Visible = true;

                label5.Text = "WAIT TILL THE END OF EXPORT!!!";
                if (Storage.Wells != null)
                    foreach (CStorage.CWell well in Storage.Wells)
                    {
                        well.IsInSec = false;
                    }

                BW_Data = new BackgroundWorker();
                BW_Data.WorkerReportsProgress = true;
                BW_Data.DoWork += Storage.Instruments.SectorExporter.ProcessDATA;
                BW_Data.RunWorkerCompleted += BW_ExportComplited;
                BW_Data.ProgressChanged += BW_ReportProgress;

                BW_Flux = new BackgroundWorker();
                BW_Flux.WorkerReportsProgress = true;
                BW_Flux.DoWork += Storage.Instruments.SectorExporter.PerformFLUXExport;
                BW_Flux.RunWorkerCompleted += BW_ExportComplited;
                BW_Flux.ProgressChanged += BW_ReportProgress;

                BW_Data.RunWorkerAsync();
                BW_Flux.RunWorkerAsync();

                //Storage.Instruments.SectorExporter.PerformFLUXExport();
                //Storage.Instruments.SectorExporter.ProcessDATA();
                Storage.MF.autoAdaptationToolStripMenuItem.Enabled = true;
                Storage.MF.runOptimizationToolStripMenuItem.Enabled = true;
                Storage.MF.SecFile = new FileStructure(Storage.Instruments.SectorExporter.Sector.name + Path.GetFileNameWithoutExtension(Storage.MF.DataFile.Data) + ".data");
                Main_Form.TSecParam sec = new Main_Form.TSecParam(Storage.Instruments.SectorExporter.Sector.name, i1 - 1, i2 - 1, j1 - 1, j2 - 1);
                if (Storage.MF.ExportedSec == null)
                    Storage.MF.ExportedSec.Add(sec);
                else
                    if (!Storage.MF.ExportedSec.Contains(sec))
                    {
                        Storage.MF.ExportedSec.Add(sec);
                    }
            }
            else
            {
                MessageBox.Show("Can't resolve BOX-indexes.");
                return;
            }
        }

        public void BW_ReportProgress(object sender, ProgressChangedEventArgs e)
        {
            if (e.ProgressPercentage == 0)
                Flux.Text = "Flux-file: " + e.UserState;
            else
                Data.Text = "Data-file: " + e.UserState;
        }

        public void BW_ExportComplited(object sender, RunWorkerCompletedEventArgs e)
        {
            if ((string)e.Result == "FLUX") Flux.Text = "Flux-file written.";
            if ((string)e.Result == "DATA") Data.Text = "Data-file written.";

            if (BW_Data.IsBusy || BW_Flux.IsBusy) return;

            button5.Enabled = true;
            button5.Visible = true;
            label5.Text = "Finished";
            Storage.IsInitialized = true;

            Storage.Instruments.SectorExporter.Draw = false;
            Storage.MF.mode = 0;
            Storage.MF.SetupViewport(ref Storage.MF.glc_map);
            Storage.MF.SetupViewport(ref Storage.MF.glc_intersectionI);
            Storage.MF.SetupViewport(ref Storage.MF.glc_intersectionJ);
            Storage.MF.glc_map.Invalidate();
            Storage.MF.glc_intersectionI.Invalidate();
            Storage.MF.glc_intersectionJ.Invalidate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Storage.Instruments.SectorExporter.Draw = false;
            Storage.MF.mode = 0;
            Storage.MF.glc_map.Invalidate();

            if (BW_Flux != null) BW_Flux.Dispose();
            if (BW_Data != null) BW_Data.Dispose();

            this.Close();
            this.Dispose();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int i1, i2, j1, j2;

            if (int.TryParse(textBox1.Text, out i1) &&
                int.TryParse(textBox2.Text, out j1) &&
                int.TryParse(textBox3.Text, out i2) &&
                int.TryParse(textBox4.Text, out j2))
            {
                textBox1.Text = (Math.Min(i1, i2)).ToString();
                textBox2.Text = (Math.Min(j1, j2)).ToString();
                textBox3.Text = (Math.Max(i1, i2)).ToString();
                textBox4.Text = (Math.Max(j1, j2)).ToString();

                if (i1 < 1 || i1 > Storage.GridInfo.NI || i2 < 1 || i2 > Storage.GridInfo.NI
                    || j1 < 1 || j1 > Storage.GridInfo.NJ || j2 < 1 || j2 > Storage.GridInfo.NJ)
                {
                    MessageBox.Show("Out of boundaries.");
                    return;
                }

                Storage.Instruments.SectorExporter.SetupBox(i1 - 1, i2 - 1, j1 - 1, j2 - 1);

                Storage.MF.UpdateDL_Sector();
                Storage.MF.glc_map.Invalidate();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            counter = 0;
            Storage.MF.mode = 15;
            button1.Enabled = false;
            button3.Enabled = false;
        }

        int counter = 0;

        public void GetIJ(int[] IJ)
        {
            switch (counter)
            {
                case 0:
                    textBox1.Text = (IJ[0] + 1).ToString();
                    textBox2.Text = (IJ[1] + 1).ToString();
                    textBox3.Text = (IJ[0] + 1).ToString();
                    textBox4.Text = (IJ[1] + 1).ToString();
                    button3_Click(null, null);
                    counter++;
                    break;

                case 1:
                    textBox3.Text = (IJ[0] + 1).ToString();
                    textBox4.Text = (IJ[1] + 1).ToString();
                    counter--;
                    button3_Click(null, null);
                    button1.Enabled = true;
                    button3.Enabled = true;
                    break;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
            this.Dispose();
        }

        private void Sector_Load(object sender, EventArgs e)
        {

        }
    }
}
