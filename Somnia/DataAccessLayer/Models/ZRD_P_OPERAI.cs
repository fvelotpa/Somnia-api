using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRD_P_OPERAI")]
public partial class ZRD_P_OPERAI
{
    [Key]
    public int ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DESCRIZIONE { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? NOME { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? COGNOME { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SESSO { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TEL { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CEL { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EMAIL { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DATAINI { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DATAFIN { get; set; }

    public int? TMP_RISORSA { get; set; }

    [Unicode(false)]
    public string? NOTE { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? OpLinea { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? codditt { get; set; }
}
