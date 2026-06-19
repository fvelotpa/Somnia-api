using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "codditt", "CodProd")]
[Table("ZRD_P_TabLinee")]
public partial class ZRD_P_TabLinee
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string CodProd { get; set; } = null!;

    [StringLength(60)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    public int? CDL { get; set; }

    public int? Magazzino { get; set; }
}
