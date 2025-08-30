using PolymorphismSamples.Properties;

namespace PolymorphismSamples
{
    public partial class FormCookie : Form
    {
        public FormCookie()
        {
            InitializeComponent();
        }

        Animal animalCookie;

        //　鳴き声ボタン
        private void buttonSing_Click(object sender, EventArgs e)
        {
            animalCookie = new Dog();
            pictureBoxDog.Image = animalCookie.Sing();
            animalCookie = new Cat();
            pictureBoxCat.Image = animalCookie.Sing();
            animalCookie = new Bird();
            pictureBoxBird.Image = animalCookie.Sing();

        }

        //　リセットボタン
        private void buttonReset_Click(object sender, EventArgs e)
        {
            animalCookie = new Dog();
            pictureBoxDog.Image = animalCookie.Reset();
            animalCookie = new Cat();
            pictureBoxCat.Image = animalCookie.Reset();
            animalCookie = new Bird();
            pictureBoxBird.Image = animalCookie.Reset();
        }
    }

    internal abstract class Animal
    {
        //　すべての動物クッキーに共通するプロパティ

        public string Color { get; set; } = "茶";

        public string Smell { get; set; } = "コーヒー";

        public string Flavor { get; set; } = "チョコレート";

        //　動物の鳴き声
        public abstract Image Sing();

        //　動物クッキーのリセット
        public abstract Image Reset();
    }


    //　Animalクラスを継承したDogクラス
    internal class Dog : Animal
    {
        public string Nose { get; set; } = "丸";
        public override Image Sing()
        {
            return Resources.DogCookieSing;
        }
        public override Image Reset()
        {
            return Resources.DogCookie;
        }
    }


    //　Animalクラスを継承したCatクラス
    internal class Cat : Animal
    {
        public string Ear { get; set; } = "丸";
        public override Image Sing()
        {
            return Resources.CatCookieSing;
        }
        public override Image Reset()
        {
            return Resources.CatCookie;
        }
    }

    //　Animalクラスを継承したBirdクラス
    internal class Bird : Animal
    {
        public string Beak { get; set; } = "三角";
        public override Image Sing()
        {
            return Resources.BirdCookieSing;
        }
        public override Image Reset()
        {
            return Resources.BirdCookie;
        }
    }
}
