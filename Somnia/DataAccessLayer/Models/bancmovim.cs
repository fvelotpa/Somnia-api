using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "bm_progr")]
[Table("bancmovim")]
[Index("codditt", "bm_conto", "bm_dataoperaz", "bm_datavaluta", Name = "bancmovim_key2")]
[Index("codditt", "bm_dataimport", "bm_dataoperaz", "bm_datavaluta", Name = "bancmovim_key3")]
public partial class bancmovim
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo movimento bancario
    /// </summary>
    [Key]
    public long bm_progr { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int bm_conto { get; set; }

    /// <summary>
    /// Cod. Abi
    /// </summary>
    public int bm_abi { get; set; }

    /// <summary>
    /// Cod. Cab
    /// </summary>
    public int bm_cab { get; set; }

    /// <summary>
    /// Data operazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime bm_dataoperaz { get; set; }

    /// <summary>
    /// Data valuta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime bm_datavaluta { get; set; }

    /// <summary>
    /// Segno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? bm_segno { get; set; }

    /// <summary>
    /// Importo dare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bm_impdare { get; set; }

    /// <summary>
    /// Importo avere
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bm_impavere { get; set; }

    /// <summary>
    /// Valuta
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string bm_valuta { get; set; } = null!;

    /// <summary>
    /// Causale
    /// </summary>
    [Unicode(false)]
    public string bm_causale { get; set; } = null!;

    /// <summary>
    /// Descrizione causale
    /// </summary>
    [Unicode(false)]
    public string? bm_descr1 { get; set; }

    /// <summary>
    /// Descrizione movimento
    /// </summary>
    [Unicode(false)]
    public string? bm_descr2 { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? bm_codfis { get; set; }

    /// <summary>
    /// Partita Iva
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? bm_pariva { get; set; }

    /// <summary>
    /// Record di tipo &apos;Saldo&apos;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bm_saldo { get; set; } = null!;

    /// <summary>
    /// Data importazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime bm_dataimport { get; set; }

    /// <summary>
    /// Esito importazione
    /// </summary>
    public short bm_esito { get; set; }

    /// <summary>
    /// Descrizione errore di importazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? bm_errore { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bm_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? bm_opnome { get; set; }
}
