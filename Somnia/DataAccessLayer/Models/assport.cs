using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("as_prog", "codditt")]
[Table("assport")]
public partial class assport
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero  progressivo (numerazione in &apos;ASTP&apos;)
    /// </summary>
    [Key]
    public int as_prog { get; set; }

    /// <summary>
    /// codice del cliente che ha emesso/giarto l&apos;assegno
    /// </summary>
    public int as_conto { get; set; }

    /// <summary>
    /// scadenza assegno
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime as_scad { get; set; }

    /// <summary>
    /// importo assegno
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_importo { get; set; }

    /// <summary>
    /// codice valuta
    /// </summary>
    public short as_codvalu { get; set; }

    /// <summary>
    /// cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal as_cambio { get; set; }

    /// <summary>
    /// importo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_impval { get; set; }

    /// <summary>
    /// codice ABI
    /// </summary>
    public int as_abi { get; set; }

    /// <summary>
    /// codice CAB
    /// </summary>
    public int as_cab { get; set; }

    /// <summary>
    /// numero conto corrente
    /// </summary>
    [StringLength(14)]
    [Unicode(false)]
    public string as_cc { get; set; } = null!;

    /// <summary>
    /// nome banca (banc1)
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string as_banca { get; set; } = null!;

    /// <summary>
    /// nome filiale (banc2)
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string as_sede { get; set; } = null!;

    /// <summary>
    /// conto cessionario
    /// </summary>
    public int as_contoce { get; set; }

    /// <summary>
    /// data registrazione prima nota di carico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime as_datcar { get; set; }

    /// <summary>
    /// numero registrazione  prima nota di carico
    /// </summary>
    public int as_numregc { get; set; }

    /// <summary>
    /// data registrazione prima nota di scarico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? as_datscar { get; set; }

    /// <summary>
    /// numero registrazione scarico
    /// </summary>
    public int as_numregs { get; set; }

    /// <summary>
    /// D=diretto P=portafoglio (attrib)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_flag { get; set; } = null!;

    /// <summary>
    /// Stato Assegno (N=Normale R=Richiamato I=Insoluto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_stass { get; set; } = null!;

    /// <summary>
    /// nome/rag.soc. debitore effettivo
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? as_debitore { get; set; }
}
