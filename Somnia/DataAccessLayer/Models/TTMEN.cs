using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codice", "codditt")]
[Table("TTMENS")]
public partial class TTMEN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codice { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? tt_descrizione { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val4 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val5 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val6 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val7 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val8 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val9 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val10 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val11 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val12 { get; set; }
}
