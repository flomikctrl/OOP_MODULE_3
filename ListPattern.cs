using System;
using System.Collections.Generic;

namespace OOP_Module3
{
    public static class ListAnalyzer
    {
        public static string AnalyzeList(List<int> list)
        {
            if (list is [var e1, var e2, var e3, var e4, var e5])
            {
                int save1 = e1;
                int save2 = e2;
                int save3 = e3;
                int save4 = e4;
                int save5 = e5;
            }

            return list switch
            {
                [1, 2, 3, 4, 5] => "Полное совпадение",
                [1, 2, 3, 4, 5, 6, 7, 8, 9] => "Список содержит все числа от 1 до 9",
                [1, ..] => "Список начинается с 1",
                [var first, var second, .., var last] => $"{first}, {second}, {last}",
                [] => "Уникальный список",
                _ => "Неизвестный формат"
            };
        }
    }
}