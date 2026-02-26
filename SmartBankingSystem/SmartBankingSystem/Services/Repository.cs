using System;
using System.Collections.Generic;
using System.Text;

namespace SmartBankingSystem.Services;

public class Repository<T>
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public List<T> GetAll() => _items;
}