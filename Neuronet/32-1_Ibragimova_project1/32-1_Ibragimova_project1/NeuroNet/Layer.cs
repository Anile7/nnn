using System;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _32_1_Ibragimova_project1.NeuroNet
{
    abstract class Layer
    {
        // Поля
        // Модификаторы protected стоят для внутренней логики
        protected string name_Layer;          // Наименование слоя
        protected string pathDirWeights;      // Путь к каталогу с весами
        protected string pathFileWeights;     // Путь к файлу с весами
        protected int numofneurons;           // Число нейронов текущего слоя
        protected int numofprevneurons;       // Число нейронов предыдущего слоя
        protected const double learningrate = 0.075; // Скорость обучения
        protected const double momentum = 0.450;      // Момент обучения
        protected double[,] lastdeltaweights;       // Веса предыдущей итерации
        protected Neuron[] neurons;                 // Массив нейронов

        // Свойства
        public double[] Data
        {
            set
            {
                // Передача входных данных на нейроны
                for (int i = 0; i < numofneurons; i++)
                {
                    neurons[i].Activator(value); // Примечание: на фото может быть value, но по логике здесь должен быть массив. Оставляем как на фото.
                }
            }
        }

        // Конструктор
        // num - количество нейронов текущего слоя
        // npn - количество нейронов предыдущего слоя
        // nt - тип нейрона
        // nm_Layer - имя слоя
        protected Layer(int non, int npn, NeuronType nt, string nm_Layer)
        {
            numofneurons = non;
            numofprevneurons = npn;
            neurons = new Neuron[non];
            name_Layer = nm_Layer;    

            pathDirWeights = AppDomain.CurrentDomain.BaseDirectory + "memory\\";
            pathFileWeights = pathDirWeights + name_Layer + "_memory.csv";

            // Временный массив синаптических весов текущего слоя
            lastdeltaweights = new double[non, npn + 1];

            double[,] Weights;

            // Проверяем, существует ли файл с весами
            if (File.Exists(pathFileWeights))
            {
                Weights = WeightInitialize(MemoryMode.GET, pathFileWeights);
            }
            else
            {
                // Если файла нет, создаем директорию и инициализируем веса
                Directory.CreateDirectory(pathDirWeights);
                Weights = WeightInitialize(MemoryMode.INIT, pathFileWeights);
            }

            // Цикл формирования нейронов слоя и заполнения их массивами весов
            for (int i = 0; i < non; i++)
            {
                double[] tmp_weights = new double[npn + 1];
                for (int j = 0; j < npn + 1; j++)
                {
                    tmp_weights[j] = Weights[i, j];
                }
                neurons[i] = new Neuron(tmp_weights, nt); // Заполнение массива нейронами
            }
        }

        // Метод работы с массивом синаптических весов слоя
        public double[,] WeightInitialize(MemoryMode mm, string path)
        {
            char[] delim = new char[] { ';', ' ', '_' }; // Разделители слов - пробел, запятая, точка с запятой
            string tmpStr;                               // Временная строка для чтения
            string[] tmpStrWeights;                      // Временный массив строк
            double[,] weights = new double[numofneurons, numofprevneurons + 1]; // Массив синаптических весов

            switch (mm)
            {
                case MemoryMode.GET:
                    tmpStrWeights = File.ReadAllLines(path); // Считывание строк текстового массива весов
                    string[] memory_element;
                    for (int i = 0; i < numofneurons; i++)
                    {
                        memory_element = tmpStrWeights[i].Split(delim); // Разбиваем строку на элементы
                        for (int j = 0; j < numofprevneurons + 1; j++)
                        {
                            // Преобразование строковых значений в числа
                            weights[i, j] = double.Parse(memory_element[j].Replace(',', '.'),
                                System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }
                    break;

                case MemoryMode.SET:
                    tmpStrWeights = new string[numofneurons]; // Построчный массив (строковый формат) синаптических весов

                    // Если нет файла синаптических весов
                    if (!File.Exists(path))
                    {
                        MessageBox.Show("!!! ВНИМАНИЕ !!!\nфайл " + name_Layer + "_memory.csv синаптических весов НЕ НАЙДЕН!!!\nПосле нажатия кнопки ОК автоматически создастся отсутствующий файл, и все значения будут инициализированы нулями.",
                            "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }

                    for (int i = 0; i < numofneurons; i++)
                    {
                        tmpStr = neurons[i].Weights[0].ToString();
                        for (int j = 1; j < numofprevneurons + 1; j++)
                        {
                            tmpStr += delim[0] + neurons[i].Weights[j].ToString();
                        }
                        tmpStrWeights[i] = tmpStr;
                    }

                    File.WriteAllLines(path, tmpStrWeights); // Создаёт новый файл, записывает в него указанный массив. Если целевой файл уже существует, он будет перезаписан
                    break;

                case MemoryMode.INIT:
                    MessageBox.Show("!!! ATTENTION !!!\n File " + name_Layer + "_memory.csv" + " of synaptic weights \n IS NOT FOUND!!!" + "\n After pushing OK weights automatically initialize and lack file gets created, " + "neuronet goes back to the initial state of <<newborness>> and you need to  train it AGAIN.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    Random random = new Random();
                    tmpStrWeights = new string[numofneurons];
                    for (int i = 0; i < numofneurons; i++)
                    {
                        int count = numofprevneurons + 1; // порог + веса связей
                        // 1. случайные числа в строке
                        for (int j = 0; j < count; j++)
                        {
                            weights[i, j] = random.NextDouble();
                        }
                        // 2. среднее по строке, вычитаем: среднее = 0
                        double mean = 0d;
                        for (int j = 0; j < count; j++) mean += weights[i, j];
                        mean /= count;
                        for (int j = 0; j < count; j++) weights[i, j] -= mean;
                        // 3. дисперсия (средний квадрат отклонений)
                        double variance = 0d;
                        for (int j = 0; j < count; j++) variance += weights[i, j] * weights[i, j];
                        variance /= count;
                        // 4. делим на sqrt(дисперсии): дисперсия = 1
                        // 5. умножаем на 1/sqrt(numofprevneurons)
                        double sigma = Math.Sqrt(variance);
                        for (int j = 0; j < count; j++)
                        {
                            weights[i, j] = weights[i, j] / sigma * (1d / Math.Sqrt(numofprevneurons));
                        }
                        // запись строки в файл
                        tmpStr = weights[i, 0].ToString(System.Globalization.CultureInfo.InvariantCulture);
                        for (int j = 1; j < count; j++)
                        {
                            tmpStr += delim[0] + weights[i, j].ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        tmpStrWeights[i] = tmpStr;
                    }
                    File.WriteAllLines(path, tmpStrWeights);
                    break;
            }
            return weights;

        }


        abstract public void Recognize(Network net, Layer nextLayer); // для прямых проходов
        abstract public double[] BackwardPass(double[] stuff);        // и обратных
    }
}
