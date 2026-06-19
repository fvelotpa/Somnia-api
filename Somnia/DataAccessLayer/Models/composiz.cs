using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Composizioni
/// </summary>
[PrimaryKey("co_codart", "codditt")]
[Table("composiz")]
public partial class composiz
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. configuratore
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string co_codconf { get; set; } = null!;

    /// <summary>
    /// Conf. speciale S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string co_speciale { get; set; } = null!;

    /// <summary>
    /// DNA prima parte
    /// </summary>
    [StringLength(240)]
    [Unicode(false)]
    public string co_codest1 { get; set; } = null!;

    /// <summary>
    /// DNA seconda parte
    /// </summary>
    [StringLength(240)]
    [Unicode(false)]
    public string co_codest2 { get; set; } = null!;

    /// <summary>
    /// DNA terza parte
    /// </summary>
    [StringLength(240)]
    [Unicode(false)]
    public string co_codest3 { get; set; } = null!;

    /// <summary>
    /// DNA quarta parte
    /// </summary>
    [StringLength(240)]
    [Unicode(false)]
    public string co_codest4 { get; set; } = null!;

    /// <summary>
    /// DNA quinta parte
    /// </summary>
    [StringLength(240)]
    [Unicode(false)]
    public string co_codest5 { get; set; } = null!;

    /// <summary>
    /// codice articolo configurato (o cod. compresso) -&gt; artico
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string co_codart { get; set; } = null!;

    /// <summary>
    /// descr. composizione
    /// </summary>
    [Unicode(false)]
    public string co_descomp { get; set; } = null!;

    /// <summary>
    /// cod. fam.
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string co_codcfam { get; set; } = null!;

    /// <summary>
    /// codice articolo della db.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string co_coddb { get; set; } = null!;

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime co_dtinval { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime co_dtfival { get; set; }

    /// <summary>
    /// Confermata config. speciale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string co_confermato { get; set; } = null!;

    /// <summary>
    /// Cliente
    /// </summary>
    public int co_conto { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short co_listino { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_ultagg { get; set; }

    /// <summary>
    /// Quantità di configurazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal co_quant { get; set; }

    /// <summary>
    /// Cod. valuta
    /// </summary>
    public short co_codvalu { get; set; }

    /// <summary>
    /// Cambio applicato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal co_cambio { get; set; }

    [InverseProperty("composiz")]
    public virtual ICollection<compca> compcas { get; set; } = new List<compca>();

    [InverseProperty("composiz")]
    public virtual ICollection<compchi> compchis { get; set; } = new List<compchi>();
}
