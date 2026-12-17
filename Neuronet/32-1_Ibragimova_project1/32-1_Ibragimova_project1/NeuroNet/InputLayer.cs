using System;
using System.IO;

namespace _32_1_Ibragimova_project1.NeuroNet
{
    class InputLayer
    {

        //  Поля
        private double[,] trainset;//100 изображений в обучающей выборке
        private double[,] testset;//10 изображений в тестовой выборке

        //Свойства
        public double [,] Trainset { get => trainset; }
        public double [,] Testset { get => testset; }

        public InputLayer(NetworkMode nm)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;  //директория, в которой экзэшник находится
            string[] tmpArrStr; //временный массив строк
            string[] tmpStr; //временный (вспомогательный)массив элементов в строке

            switch (nm)
            {
                case NetworkMode.Train:

                    tmpArrStr = File.ReadAllLines(path + "train.txt");
                    trainset = new double[tmpArrStr.Length, 16];

                    for (int i = 0; i < tmpArrStr.Length; i++)
                    {
                        tmpStr = tmpArrStr[i].Split(' ');

                        for (int j = 0; j < 16; j++)
                        {
                            trainset[i, j] = double.Parse(tmpStr[j]);
                        }
                    }
                    break;
                case NetworkMode.Test:
                    tmpArrStr = File.ReadAllLines(path + "test.txt");
                    testset = new double[tmpArrStr.Length, 16];

                    for (int i = 0; i < tmpArrStr.Length; i++)
                    {
                        tmpStr = tmpArrStr[i].Split(' ');

                        for (int j = 0; j < 16; j++)

                        {
                            testset[i, j] = double.Parse(tmpStr[j]);
                        }
                    }
                    break;
            }
        }

        public void Shuffling_Array_Rows(double[,] arr)
        {
            int j;
            Random rnd = new Random();
            int rows = arr.GetLength(0), cols = arr.GetLength(1);

            for (int i = rows - 1; i > 0; i--)
            {
                j = rnd.Next(i + 1);
                for (int c = 0; c < cols; c++)
                {
                    double t = arr[i, c];
                    arr[i, c] = arr[j, c];
                    arr[j, c] = t;
                }
            }
        }

    }
}
