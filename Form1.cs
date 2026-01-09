using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace 碧蓝辅助工具
{
    
    public partial class Form1 : Form
    {
        NodeLable nodeLable = new NodeLable();//节点绘制的接口实例,快速绘制节点
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            
            
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Pen myPen;
            myPen = new System.Drawing.Pen(System.Drawing.Color.Tomato);
            myPen.Color = System.Drawing.Color.Tomato;
            Graphics g;
            g = this.CreateGraphics();
            e.Graphics.DrawLine(myPen, 10, 10, 100, 100);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Hello");

                this.Controls.Add(nodeLable.CreatLabel(new Point(50, 50), "hello"));

            
        }
    }
}
