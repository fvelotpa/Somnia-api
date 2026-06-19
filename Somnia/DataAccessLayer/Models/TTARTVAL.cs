using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ax_codart", "ax_codvalu", "codditt")]
[Table("TTARTVAL")]
public partial class TTARTVAL
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ax_codart { get; set; } = null!;

    /// <summary>
    /// Codice valuta/lingua
    /// </summary>
    [Key]
    public short ax_codvalu { get; set; }

    /// <summary>
    /// Descrizione articolo (in lingua)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ax_descr { get; set; }

    /// <summary>
    /// Descrizione articolo (2.a parte)(in lingua)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ax_desint { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_ultagg { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ax_note { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? ax_desart { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ax_desling { get; set; }
}
