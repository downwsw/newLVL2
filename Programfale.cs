using System;

namespace MusicTask
{
    class Program
    {
        static void Main(string[] args)
        {
            Violin violin = new Violin();
            Trombone trombone = new Trombone();
            Ukulele ukulele = new Ukulele();
            Cello cello = new Cello();

            violin.Show();
            violin.Desc();
            violin.Sound();
            violin.History();
            Console.WriteLine();

            trombone.Show();
            trombone.Desc();
            trombone.Sound();
            trombone.History();
            Console.WriteLine();

            ukulele.Show();
            ukulele.Desc();
            ukulele.Sound();
            ukulele.History();
            Console.WriteLine();

            cello.Show();
            cello.Desc();
            cello.Sound();
            cello.History();

            Console.ReadKey();
        }
    }

    class MusicalInstrument
    {
        protected string name;
        protected string characteristics;

        public MusicalInstrument(string name, string characteristics)
        {
            this.name = name;
            this.characteristics = characteristics;
        }

        public virtual void Sound()
        {
            Console.WriteLine("Звук інструмента");
        }

        public void Show()
        {
            Console.WriteLine("Назва інструмента: " + name);
        }

        public void Desc()
        {
            Console.WriteLine("Характеристика: " + characteristics);
        }

        public virtual void History()
        {
            Console.WriteLine("Історія створення...");
        }
    }

    class Violin : MusicalInstrument
    {
        public Violin() : base("Скрипка", "Смичковий струнний інструмент високого регістру")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Звук: Ніжний та протяжний");
        }

        public override void History()
        {
            Console.WriteLine("Історія: Скрипка з'явилася в Італії на початку XVI століття.");
        }
    }

    class Trombone : MusicalInstrument
    {
        public Trombone() : base("Тромбон", "Мідний духовий інструмент басово-тенорового регістру")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Звук: Гучний та металевий");
        }

        public override void History()
        {
            Console.WriteLine("Історія: Тромбон з'явився у XV столітті як вдосконалення труби.");
        }
    }

    class Ukulele : MusicalInstrument
    {
        public Ukulele() : base("Укулеле", "Гавайський чотириструнний щипковий інструмент")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Звук: Веселий та легкий");
        }

        public override void History()
        {
            Console.WriteLine("Історія: Укулеле з'явилося на Гаваях у 1880-х роках.");
        }
    }

    class Cello : MusicalInstrument
    {
        public Cello() : base("Віолончель", "Смичковий струнний інструмент басового регістру")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Звук: Глибокий та насичений");
        }

        public override void History()
        {
            Console.WriteLine("Історія: Віолончель відома з першої половини XVI століття.");
        }
    }
}