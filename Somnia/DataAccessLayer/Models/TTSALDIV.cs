using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "SA_SEZBIL", "SA_GRUPPO", "SA_CLASSE", "SA_MASTRO", "SA_SOTCON", "codditt")]
[Table("TTSALDIV")]
public partial class TTSALDIV
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal SA_SEZBIL { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal SA_GRUPPO { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal SA_CLASSE { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal SA_MASTRO { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal SA_SOTCON { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SA_DESCR { get; set; }

    [Column(TypeName = "money")]
    public decimal SA_SALDO { get; set; }

    [Column(TypeName = "money")]
    public decimal SA_SALDOVAL { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESSEZ { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESGRU { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESMAS { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SA_TIPO { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SA_SEGNOGRUPPO { get; set; }

    public int SA_CONTO { get; set; }

    public short SA_CODVALU { get; set; }
}
