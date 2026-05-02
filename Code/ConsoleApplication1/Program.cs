using System;
using System.Threading;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;

namespace ReferenceTest
{
    class Program
    {
        static void Main(string[] args)
        {
            LotsOfItems items = new LotsOfItems();
            items.Draw();
            items.StartSorting();
            while (!Console.KeyAvailable)
            {
                items.Update();
                items.Draw();
                Thread.Sleep(100);
            }

            Console.ReadLine();
        }

    }

    class LotsOfItems
    {

        Random rnd = new Random();
        int numberofitems = 100;
        int numberofitemsdivisor = 4;
        int minimumsleep = 50;

        MyItem[] itempool;
        MyItem[] itempoolsorted;
        MyItem[] tempitems;
        object sortlock = new object();


        public LotsOfItems()
        {
            itempool = new MyItem[numberofitems];
            itempoolsorted = new MyItem[numberofitems];
            tempitems = new MyItem[numberofitems];

            for (int i = 0; i < numberofitems; i++)
            {
                itempool[i] = new MyItem(i, "cell nr " + i, rnd);
                itempoolsorted[i] = itempool[i];
                tempitems[i] = itempool[i];
            }
        }

        public void Update()
        {
            for (int i = 0; i < numberofitems; i++)
            {
                itempool[i].Update();
            }
        }

        public void Draw()
        {
            Console.Clear();
            lock (sortlock)
            {
                for (int i = 0; i < numberofitems; i++)
                {
                    itempoolsorted[i].Draw();
                }
            }
        }

        public void StartSorting()
        {
            Thread sorter = new Thread(SortLoop);
            sorter.IsBackground = true;
            sorter.Start();
        }

        void SortLoop()
        {
            string traceText = "Sort pass... ";
            int sleep = 200;
            int swapcount;
            Thread.Sleep(3000);
            MyItem titem;
            while (!Console.KeyAvailable)
            {
                swapcount = 0;

                MyItem[] titems = itempoolsorted;
                for (int i = 0; i < numberofitems - 1; i++)
                {
                    if (tempitems[i].Distance < tempitems[i + 1].Distance)
                    {
                        swapcount++;
                        titem = tempitems[i];
                        tempitems[i] = tempitems[i + 1];
                        tempitems[i + 1] = titem;
                    }
                }

                sleep += ((numberofitems / numberofitemsdivisor) - swapcount);
                if (sleep < minimumsleep) sleep = minimumsleep;
                System.Diagnostics.Trace.WriteLine(traceText + sleep);
                lock (sortlock)
                {
                    itempoolsorted = tempitems;
                    tempitems = titems;
                }
                Thread.Sleep(sleep);
            }
        }
    }

    class MyItem
    {
        Random rnd;

        public int PoolIndex;
        public float Distance;
        public string Data;

        public MyItem(int index, string data, Random r)
        {
            PoolIndex = index;
            Data = data;
            rnd = r;
            Distance = (float)(100 + rnd.NextDouble());
        }

        public void Update()
        {
            Distance += (float)((rnd.NextDouble() - 0.5d) * 1);
        }


        public void Draw()
        {
            string txt = Data + "\t" + Distance;
            Console.WriteLine(txt);
        }
    }
}

