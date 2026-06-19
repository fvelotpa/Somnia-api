using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "mz_idmov")]
[Table("movspezz")]
public partial class movspezz
{
    /// <summary>
    /// Cod. Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Id. Movimento
    /// </summary>
    [Key]
    public int mz_idmov { get; set; }

    /// <summary>
    /// barra o piatto d&apos;acquisto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mz_barra { get; set; } = null!;

    /// <summary>
    /// Cod. Tipo Barra 
    /// </summary>
    public int mz_codtiba { get; set; }

    /// <summary>
    /// Lunghezza lato maggiore pezzo finito
    /// </summary>
    public int mz_lunglatosup { get; set; }

    /// <summary>
    /// Angolo taglio 1
    /// </summary>
    public int mz_angtagsx { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mz_vertagsx { get; set; } = null!;

    /// <summary>
    /// Angolo taglio 2
    /// </summary>
    public int mz_angtagdx { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mz_vertagdx { get; set; } = null!;

    /// <summary>
    /// Data ordine/impegno
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mz_dataordimp { get; set; }

    /// <summary>
    /// Data carico/scarico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mz_datacarscar { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mz_qtaord { get; set; }

    /// <summary>
    /// Quantità impegnata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mz_qtaimp { get; set; }

    /// <summary>
    /// Quantità caricata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mz_qtacar { get; set; }

    /// <summary>
    /// Quantità scaricata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mz_qtascar { get; set; }

    /// <summary>
    /// Tipo ord./doc.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mz_ortipo { get; set; }

    /// <summary>
    /// Anno ord./doc.
    /// </summary>
    public short mz_oranno { get; set; }

    /// <summary>
    /// Serie ord./doc.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mz_orserie { get; set; }

    /// <summary>
    /// Numero ord./doc.
    /// </summary>
    public int mz_ornum { get; set; }

    /// <summary>
    /// Riga ord./doc.
    /// </summary>
    public int mz_orriga { get; set; }

    /// <summary>
    /// Id. Gruppo nesting
    /// </summary>
    public int mz_idgruppo { get; set; }

    /// <summary>
    /// lato profilo (N=normale, I=inverso)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mz_latoprof { get; set; } = null!;

    /// <summary>
    /// Disponib. esclusa dai nesting
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mz_escluso { get; set; } = null!;
}
