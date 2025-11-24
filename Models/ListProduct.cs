using System.ComponentModel.DataAnnotations.Schema;
using SQLite;

namespace GinjoveanuDragosLab7.Models;

public class ListProduct
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }
    [SQLiteNetExtensions.Attributes.ForeignKey(typeof(ShopList))]
    public int ShopListID { get; set; }
    public int ProductID { get; set; }
}