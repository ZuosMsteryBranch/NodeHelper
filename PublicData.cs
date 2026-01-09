using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
//using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 碧蓝辅助工具
{
    public class PublicData
    {
        public  List<NodePoint> points = new List<NodePoint>();//绘图区域曲线点的集合
        public  List<Label> _labels = new List<Label>();       //节点的标签集合
        
    }
    /// <summary>
    /// 公共变量区,请严格按照计划访问
    /// </summary>
    public class Global_Value
    {
        /// <summary>
        /// 主变量,请严格按照计划访问
        /// </summary>
        public static PublicData MainData = new PublicData();
    }
        public class NodePoint
    { 
        Point p1 = new Point();
        Point p2 = new Point();
        Point c1 = new Point();
        Point c2 = new Point();
        string startPint = "None";
        string endPint = "None";
    };
    public class NodeLable
    {
        /// <summary>
        /// 创建一个标签,并且返回其实例
        /// </summary>
        /// <param name="posion">创建位置</param>
        /// <param name="faceString">创建文本</param>
        /// <returns></returns>
        public Label CreatLabel(Point posion, string faceString)
        {
            Label label = new Label();
            label.Text = faceString;
            label.Location = posion;
            label.BackColor = Color.White;
            label.Name = "Label_Name" + (Global_Value.MainData._labels.Count + 1).ToString();
            label.AutoSize = true;
            label.Visible = true;
            label.Font = new Font("宋体", 12);
            label.ForeColor = Color.Black;
            label.MouseDown += ExempleButton_MouseDown;
            label.MouseUp += ExempleButton_MouseUp;
            label.MouseMove += ExempleButton_MouseMove;
            label.TabIndex = 100 + Global_Value.MainData._labels.Count;
            label.BringToFront();
            Global_Value.MainData._labels.Add(label);
            label.Show();
            return label;

        }
        bool Moving = false;                // 标识是否在拖动控件
        Point MouseFirstLocation;           // 鼠标按下时, 相对于控件的坐标
        private void ExempleButton_MouseDown(object sender, MouseEventArgs e)
        {
            Label mysender = (Label)sender;
            mysender.BackColor = Color.Blue;
            Moving = true;                                                   // 表示进入拖动控件的状态
            Point MousePoint = Control.MousePosition;                        // 获取鼠标相对屏幕的坐标
            MouseFirstLocation = mysender.PointToClient(MousePoint);    // 获取坐标相对于控件的相对坐标并赋值给MouseFirstLocation
        }
        private void ExempleButton_MouseMove(object sender, MouseEventArgs e)
        {
            Label mysender = (Label)sender;
            if (Moving)
            {
                Point MousePoint = Control.MousePosition;                                                                                                   // 获取鼠标相对屏幕的坐标
                Point MousePointToContainer = mysender.Parent.PointToClient(MousePoint);                                                               // 获取鼠标相对控件父容器的坐标
                Point ControlNewLocation = new Point(MousePointToContainer.X - MouseFirstLocation.X, MousePointToContainer.Y - MouseFirstLocation.Y);       // 计算控件应处于的, 新的坐标
                mysender.Location = ControlNewLocation;                                                                                                // 移动控件
            }
        }
        private void ExempleButton_MouseUp(object sender, MouseEventArgs e)
        {
            Label mysender = (Label)sender;
            mysender.BackColor = Color.White;
            Moving = false;                                                  // 脱离拖动控件的状态

        }
    }
    
    
}
