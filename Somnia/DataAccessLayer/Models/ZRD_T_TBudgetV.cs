using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "codditt", "anno", "IDBudget")]
[Table("ZRD_T_TBudgetV")]
public partial class ZRD_T_TBudgetV
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int anno { get; set; }

    [Key]
    public int IDBudget { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    public int? ListinoBase { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Note { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CheckOut { get; set; }
}
