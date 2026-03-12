using System;
using System.Threading;

namespace AI2026TESTEspagneProjetManuel
{
    internal class Program
    {
        static System.Timers.Timer timer = new System.Timers.Timer(1000);

        static public double[][][] Weights { get; set; }
        static public double[][] Hidden { get; set; }
        static public double[][] Input { get; set; }
        static public double[][] Output { get; set; }

        static Random createWeights = new Random();
        static int compteur = 0;
        static readonly object lockObj = new object();

        static void Main()
        {
            Console.WriteLine("Hola Mundo ");

            // Initialize Output (1 sample, 3 output neurons)
            Output = new double[1][];
            for (int i = 0; i < Output.Length; i++)
            {
                Output[i] = new double[3];
                for (int j = 0; j < Output[i].Length; j++)
                {
                    Output[i][j] = createWeights.NextDouble() * 0.1 + 0.5;
                }
            }

            // Initialize Input (1 sample, 2 input features)
            Input = new double[1][];
            for (int i = 0; i < Input.Length; i++)
            {
                Input[i] = new double[2];
                for (int j = 0; j < Input[i].Length; j++)
                {
                    Input[i][j] = createWeights.NextDouble() * 0.1 + 0.5;
                }
            }

            // Initialize Hidden (2 layers, each with 5 neurons)
            Hidden = new double[2][];
            for (int i = 0; i < Hidden.Length; i++)
            {
                Hidden[i] = new double[5];
                for (int j = 0; j < Hidden[i].Length; j++)
                {
                    Hidden[i][j] = createWeights.NextDouble() * 0.1 + 0.5;
                }
            }

            // Initialize Weights [inputLayer][inputNeuron][hiddenNeuron]
            // For a neural network with 1 sample, 2 inputs, 2 hidden layers of 5 neurons each
            Weights = new double[2][][]; // 2 layers of weights (input->hidden1, hidden1->hidden2)

            // First layer weights (input -> hidden layer 1)
            Weights[0] = new double[Input[0].Length][]; // 2 input neurons

            for (int j = 0; j < Input[0].Length; j++)
            {
                Weights[0][j] = new double[Hidden[0].Length]; // 5 hidden neurons
                for (int k = 0; k < Weights[0][j].Length; k++)
                {
                    Weights[0][j][k] = createWeights.NextDouble();
                }
            }

            // Second layer weights (hidden layer 1 -> hidden layer 2)
            Weights[1] = new double[Hidden[0].Length][]; // 5 neurons from first hidden layer
            for (int j = 0; j < Hidden[0].Length; j++)
            {
                Weights[1][j] = new double[Hidden[1].Length]; // 5 neurons in second hidden layer
                for (int k = 0; k < Weights[1][j].Length; k++)
                {
                    Weights[1][j][k] = createWeights.NextDouble();
                }
            }

            // Start the thread
            Thread t = new Thread(new ThreadStart(() =>
            {
                while (true)
                {
                    lock (lockObj)
                    {
                        compteur++;
                    }
                    TestThread();
                    Thread.Sleep(200);
                }
            }));
            t.Start();

            // Keep the main thread running
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }

        static void TestThread()
        {
            lock (lockObj)
            {
                Console.WriteLine($"Hola Mundo 2 - Compteur: {compteur}");
            }

            // Display Output
            lock (lockObj)
            {
                Console.WriteLine("\n--- Output Values ---");
                for (int i = 0; i < Output.Length; i++)
                {
                    for (int j = 0; j < Output[i].Length; j++)
                    {
                        Console.WriteLine($"Output[{i}][{j}] = {Output[i][j]:F4}");
                    }
                }
            }
            // Display Input
            Console.WriteLine("\n--- Input Values ---");
            lock (lockObj)
            {
                for (int i = 0; i < Input.Length; i++)
                {
                    for (int j = 0; j < Input[i].Length; j++)
                    {
                        Console.WriteLine($"Input[{i}][{j}] = {Input[i][j]:F4}");
                    }
                }
            }
            // Display Hidden
            Console.WriteLine("\n--- Hidden Layer Values ---");
            lock (lockObj)
            {
                for (int i = 0; i < Hidden.Length; i++)
                {
                    for (int j = 0; j < Hidden[i].Length; j++)
                    {
                        Console.WriteLine($"Hidden[{i}][{j}] = {Hidden[i][j]:F4}");
                    }
                }
            }
            // Display Weights
            Console.WriteLine("\n--- Weights Values ---");
            lock (lockObj)
            {
                for (int i = 0; i < Weights.Length; i++)
                {
                    Console.WriteLine($"Layer {i} weights:");
                    for (int j = 0; j < Weights[i].Length; j++)
                    {
                        for (int k = 0; k < Weights[i][j].Length; k++)
                        {
                            Console.WriteLine($"Weights[{i}][{j}][{k}] = {Weights[i][j][k]:F4}");
                        }
                    }
                }
                lock (lockObj)
                {
                    Console.WriteLine(new string('-', 50));
                }
            }
        }
    }
}