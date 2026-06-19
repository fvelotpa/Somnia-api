using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "codditt", "Anno", "Serie", "Numero")]
[Table("ZRD_M_K_TestOrd")]
public partial class ZRD_M_K_TestOrd
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int Anno { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string Serie { get; set; } = null!;

    [Key]
    public int Numero { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Data { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Descrizione { get; set; }
}
