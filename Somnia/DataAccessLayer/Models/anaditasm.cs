using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : studi AS-dettaglio righe quadro M
/// </summary>
[PrimaryKey("codditt", "asm_numesco", "asm_numprog")]
[Table("anaditasm")]
public partial class anaditasm
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero esercizio contabile
    /// </summary>
    [Key]
    public short asm_numesco { get; set; }

    /// <summary>
    /// Progressivo di memorizzazione dati studi
    /// </summary>
    [Key]
    public short asm_numprog { get; set; }

    /// <summary>
    /// Studi presenti in apposito elenco ? (S/N) (S=no rich.luogo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string asm_studipar { get; set; } = null!;

    /// <summary>
    /// Se rich.luogo : progressivo sede anagrafica generale
    /// </summary>
    public short asm_coddest { get; set; }

    /// <summary>
    /// Attività soggetta ad aggio ?  (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string asm_stuflagg { get; set; } = null!;

    /// <summary>
    /// se no : codice attività   (se aggio=stampare RICAGG)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string asm_stucodat { get; set; } = null!;

    /// <summary>
    /// Annotazione distinta        ?  (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string asm_stufldis { get; set; } = null!;

    /// <summary>
    /// Eventuale causa di esclusione (1,2,3,4) (0=soggetta)
    /// </summary>
    public short? asm_stucaues { get; set; }
}
