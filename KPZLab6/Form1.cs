using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KPZLab6
{
    public partial class Form1 : Form
    {
        private FishFactory _factory;
        private Stavok _stavok;
        private Timer _timer;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _factory = new FishFactory();
            _stavok = new Stavok(_factory);

            //таймер для руху
            _timer = new Timer { Interval = 80 };
            _timer.Tick += (s, args) => _stavok.MoveAll(pondPanel);

            cbTypes.Items.Add("karas");
            cbTypes.Items.Add("korop");
            cbTypes.Items.Add("krasnopirka");
            cbTypes.Items.Add("schuka");
            cbTypes.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string type = cbTypes.SelectedItem.ToString();

            // динамічний пошук зображення в ресурсах по назві
            Image img = GetResourceImageByName(type);

            _stavok.AddFish(type, img, pondPanel);
        }
        // Допоміжний метод для отримання зображення з ресурсів за його строковою назвою
        private Image GetResourceImageByName(string resourceName)
        {
            // получаєм об'єкт ресурсу
            object resource = Properties.Resources.ResourceManager.GetObject(
                resourceName,
                Properties.Resources.Culture
            );

            //вертаєм знайдене зображення
            return resource as Image ?? Properties.Resources.karas;
        }

        private void pondPanel_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            _timer.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _timer.Stop();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _timer.Stop();
            _stavok.Clear(pondPanel);
        }
    }

}
