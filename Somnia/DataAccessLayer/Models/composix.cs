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
[Table("composix")]
public partial class composix
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// codice articolo configurato (o cod. compresso) -&gt; artico
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string co_codart { get; set; } = null!;

    /// <summary>
    /// Cod. configuratore (art. neutro)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string co_codconf { get; set; } = null!;

    /// <summary>
    /// Conf. speciale S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string co_speciale { get; set; } = null!;

    /// <summary>
    /// DNA (seq. dei casid , in forma di stringone)
    /// </summary>
    [Unicode(false)]
    public string co_codest1 { get; set; } = null!;

    /// <summary>
    /// descr. composizione
    /// </summary>
    [Unicode(false)]
    public string co_descomp { get; set; } = null!;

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

    /// <summary>
    /// codice articolo configurato padre (solo per i semilav. )
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string co_codartp { get; set; } = null!;

    /// <summary>
    /// Cod. combinazione (sintetizza sequanza dna caselle selezionate)
    /// </summary>
    public int co_codcombin { get; set; }

    /// <summary>
    /// operatore che ha effettuato l&apos;ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string co_opnome { get; set; } = null!;

    /// <summary>
    /// note relative alla composizione
    /// </summary>
    [Unicode(false)]
    public string? co_note { get; set; }

    [InverseProperty("composix")]
    public virtual ICollection<compcax> compcaxes { get; set; } = new List<compcax>();
}
