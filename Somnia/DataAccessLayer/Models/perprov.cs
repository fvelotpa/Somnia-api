using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Percentuali di provvigioni
/// </summary>
[PrimaryKey("codditt", "per_codcage", "per_codart", "per_conto", "per_clpran", "per_clprar", "per_datagg", "per_codtpro", "per_coddest")]
[Table("perprov")]
[Index("per_codart", Name = "perprov_per_key2")]
public partial class perprov
{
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

    /// <summary>
    /// timestamp per concorrenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime per_ultagg { get; set; }

    /// <summary>
    /// Codice Destinazione (non gestito)
    /// </summary>
    [Key]
    public int per_coddest { get; set; }
}
