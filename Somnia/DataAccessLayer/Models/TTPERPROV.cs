using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("per_codart", "per_codcage", "per_conto", "per_clpran", "per_clprar", "per_codtpro", "per_datagg", "instid", "codditt")]
[Table("TTPERPROV")]
public partial class TTPERPROV
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Agente
    /// </summary>
    [Key]
    public short per_codcage { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string per_codart { get; set; } = null!;

    /// <summary>
    /// Cod. Cliente
    /// </summary>
    [Key]
    public int per_conto { get; set; }

    /// <summary>
    /// Classe Provv. cliente
    /// </summary>
    [Key]
    public short per_clpran { get; set; }

    /// <summary>
    /// Classe Provv. Articolo
    /// </summary>
    [Key]
    public short per_clprar { get; set; }

    /// <summary>
    /// Perc. di provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal per_provv { get; set; }

    /// <summary>
    /// Data decorrenza/Aggiornamento
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime per_datagg { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime per_datscad { get; set; }

    /// <summary>
    /// Cod.  promozione
    /// </summary>
    [Key]
    public short per_codtpro { get; set; }

    /// <summary>
    /// Valore provvigione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal per_vprovv { get; set; }

    /// <summary>
    /// Un. misura (rel. a vprovv)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string per_unmis { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? per_desart { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? per_descr1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? per_descpar { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? per_descpan { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? per_destpro { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? per_descage { get; set; }

    /// <summary>
    /// timestamp per concorrenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime per_ultagg { get; set; }
}
