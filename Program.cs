using System.IO.Compression;
using SortingAlgorithms;
using SortingAlgorithms.INT;
using SortingAlgorithms.STRING;


var data = (int[])FileManager.LoadFile("", true);

ISort sorter = new QuickSortINT();
var handler = new SortHandler(TimeSpan.FromHours(1));

await handler.TestSort(sorter, data);

