using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using webapi.Models.webapi.Models;
using webapi.Services;

namespace webapi.ViewModels
{
    internal class MainViewModel : ViewModelBase
    {
        ICommand _loadApi;
        IProductAPIService _productAPIService;
        public MainViewModel(IProductAPIService productAPIService) 
        {
            _productAPIService = productAPIService;
            _loadApi = new Commands.RelayCommand((object obj) => { LoadJSON(); }); 
        }

        public ICommand LoadApi 
        {
            get => _loadApi;
            set => _loadApi = value;
        }

        private ObservableCollection<Product> _products;
        public ObservableCollection<Product> Products
        {
            get => _products;
            set
            {
                _products = value;
                OnPropertyChanged(nameof(Products));
            }
        }

        private ObservableCollection<string> _categories;
        public ObservableCollection<string> Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                OnPropertyChanged(nameof(Categories));
            }
        }

        private string _selectedCategory;
        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));

                ProductsView.Filter = item =>
                {
                    var product = item as Product;
                    if (product == null) return false;
                    return string.IsNullOrEmpty(SelectedCategory)
                        || SelectedCategory == "All"
                        || product.Category == SelectedCategory;
                };

                if (SelectedCategory != "All" || !string.IsNullOrEmpty(SelectedCategory))
                {
                    List<decimal> prices = new List<decimal>();
                    foreach (var item in Products)
                    {
                        if (item.Category == SelectedCategory)
                        {
                            prices.Add(item.Price);
                        }
                    }
                    AvgPrice = Math.Round(prices.Average(), 2);
                }
                else
                {
                    List<decimal> prices = new List<decimal>();
                    foreach (var item in Products)
                    {
                        prices.Add(item.Price);
                    }
                    AvgPrice = Math.Round(prices.Average(), 2);
                }

                ProductsView?.Refresh();
            }
        }

        private ICollectionView _productsView;
        public ICollectionView ProductsView
        {
            get => _productsView;
            set
            {
                _productsView = value;
                OnPropertyChanged(nameof(ProductsView));
            }
        }

        private decimal _avgPrice;
        public decimal AvgPrice
        {
            get => _avgPrice;
            set
            {
                _avgPrice = value;
                OnPropertyChanged(nameof(AvgPrice));
            }
        }

        private void LoadJSON()
        {
            var results = _productAPIService.GetProducts();

            if (results != null)
            {
                Products = new ObservableCollection<Product>(results.Products);
                ProductsView = CollectionViewSource.GetDefaultView(Products);
             
                Categories = new ObservableCollection<string>();
                Categories.Add("All");
                foreach (var product in Products)
                {
                    if (!Categories.Contains(product.Category))
                    {
                        Categories.Add(product.Category);
                    } 
                }
            }
        }
    }
}
