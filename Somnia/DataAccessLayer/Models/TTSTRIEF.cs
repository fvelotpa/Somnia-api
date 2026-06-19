using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "sc_conto", "sc_annpar", "sc_alfpar", "sc_numpar", "sc_numrata", "sc_integr", "codditt")]
[Table("TTSTRIEF")]
public partial class TTSTRIEF
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int sc_conto { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    [Key]
    public int sc_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero partita
    /// </summary>
    [Key]
    public int sc_numpar { get; set; }

    /// <summary>
    /// Numero rata
    /// </summary>
    [Key]
    public short sc_numrata { get; set; }

    /// <summary>
    /// Codice valuta
    /// </summary>
    public short sc_codvalu { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sc_cambio { get; set; }

    /// <summary>
    /// Reg. di pn integrativa
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sc_integr { get; set; } = null!;
}
