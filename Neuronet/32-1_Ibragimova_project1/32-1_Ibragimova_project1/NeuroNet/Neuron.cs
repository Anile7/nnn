using static System.Math;

namespace _32_1_Ibragimova_project1.NeuroNet
{
    class Neuron
    {
        private NeuronType type;
        private double[] weights;
        private double[] inputs;
        private double output;
        private double derivative;

        private double a = 4.0d;
        public double Derivative { get { return derivative; } }

        public double[] Weights { get { return weights; } set { weights = value; } }
        public double[] Inputs { get { return inputs; } }
        public double Output { get { return output; } }

        public Neuron(double[] memoryWeights, NeuronType typeNeuron)
        {
            type = typeNeuron;
            weights = memoryWeights;
        }

        public void Activator(double[] i)
        {
            inputs = i;
            double sum = weights[0];

            for (int j = 0; j < inputs.Length; j++)
            {
                sum += inputs[j] * weights[j+1];
            }

            switch (type)
            {
                case NeuronType.Hidden:
                    output = Logistic(sum); //метод в соответствии с инд. заданием
                    derivative = Logistic_Derivativator(sum);
                    break;

                case NeuronType.Output:
                    output = Exp(sum);
                    break;

            }
        }

        private double Logistic(double sum)
        {
            return 1.0 / (1.0 + Exp(-a*sum));
        }

        private double Logistic_Derivativator(double sum)
        {
            double s = Logistic(sum);
            return a * s * (1 - s);
        }


    }
}
