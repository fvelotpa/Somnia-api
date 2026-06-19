using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti del conto lavoro attivo
/// </summary>
[Table("movcla")]
public partial class movcla
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo documento carico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_intipo { get; set; } = null!;

    /// <summary>
    /// Anno documento carico
    /// </summary>
    public short mc_inanno { get; set; }

    /// <summary>
    /// Serie documento carico
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mc_inserie { get; set; } = null!;

    /// <summary>
    /// Numero documento carico
    /// </summary>
    public int mc_innum { get; set; }

    /// <summary>
    /// Riga documento carico
    /// </summary>
    public int mc_inriga { get; set; }

    /// <summary>
    /// Tipo documento scarico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_outipo { get; set; } = null!;

    /// <summary>
    /// Anno documento scarico
    /// </summary>
    public short mc_ouanno { get; set; }

    /// <summary>
    /// Serie documento scarico
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mc_ouserie { get; set; } = null!;

    /// <summary>
    /// Numero documento scarico
    /// </summary>
    public int mc_ounum { get; set; }

    /// <summary>
    /// Riga documento scarico
    /// </summary>
    public int mc_ouriga { get; set; }

    /// <summary>
    /// 1= carico, -1 =scarico
    /// </summary>
    public short mc_carscar { get; set; }

    /// <summary>
    /// Cod. articolo caricato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mc_incodart { get; set; } = null!;

    /// <summary>
    /// Quant. caricate
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_inquant { get; set; }

    /// <summary>
    /// Colli caricati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_incolli { get; set; }

    /// <summary>
    /// Cod. articolo scaricato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mc_oucodart { get; set; } = null!;

    /// <summary>
    /// Quant. scaricate
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_ouquant { get; set; }

    /// <summary>
    /// Colli scaricati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_oucolli { get; set; }

    /// <summary>
    /// Coeffic. di consumo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_coefcons { get; set; }

    /// <summary>
    /// Note da mm_note righe U di movmag
    /// </summary>
    [Unicode(false)]
    public string? mc_note { get; set; }

    /// <summary>
    /// fase (art. gest. a fasi)
    /// </summary>
    public short mc_infase { get; set; }

    /// <summary>
    /// fase (art. gest. a fasi)
    /// </summary>
    public short mc_oufase { get; set; }

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mc_indatdoc { get; set; }

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mc_oudatdoc { get; set; }

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int mc_progr { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int mc_conto { get; set; }

    /// <summary>
    /// Flag evaso totalmente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flevas { get; set; } = null!;

    /// <summary>
    /// Codice magazzino
    /// </summary>
    public short mc_incodmaga { get; set; }

    /// <summary>
    /// Codice magazzino
    /// </summary>
    public short mc_oucodmaga { get; set; }
}
