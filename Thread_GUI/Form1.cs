using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Thread_GUI
{
    public partial class Form1 : Form
    {
        PrimeThread pt1;
        PrimeThread pt2;
        Thread thread1;
        Thread thread2;
        
        public Form1()
        {
            InitializeComponent();
            pt1 = new PrimeThread();
            pt2 = new PrimeThread();
            //thread1 = new Thread(threadMethod);
            thread2 = new Thread(threadMethod);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            thread1 = new Thread(threadMethod);
            pt1.tmp_val = Int32.Parse(textBoxPN1.Text);
            pt1.ThreadFlag = 0;
            thread1.Start(pt1);            
        }

        static void threadMethod(object tmp)
        {
            PrimeThread pt = tmp as PrimeThread;
            pt.PrimeNumberChecker();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            thread2 = new Thread(threadMethod);
            pt2.tmp_val = Int32.Parse(textBoxPN2.Text);
            pt2.ThreadFlag = 0;
            thread2.Start(pt2);            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pt1.ThreadFlag == 1)
            {
                textBoxResult1.Text = pt1.IsPrime;
                
            }
            else textBoxResult1.Text = "쓰레드 동작중";

            if (pt2.ThreadFlag == 1)
            {
                textBoxResult2.Text = pt2.IsPrime;
                
            }
            else textBoxResult2.Text = "쓰레드 동작중";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pt1.ThreadFlag = 0;
            textBoxPN1.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pt2.ThreadFlag = 0;
            textBoxPN2.Clear();
        }
    }
}
