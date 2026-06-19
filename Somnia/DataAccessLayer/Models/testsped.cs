using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ts_anno", "ts_progr")]
[Table("testsped")]
public partial class testsped
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ts_anno { get; set; }

    /// <summary>
    /// ID progressivo
    /// </summary>
    [Key]
    public int ts_progr { get; set; }

    /// <summary>
    /// Tipo spedizione
    /// </summary>
    public int ts_tipo { get; set; }

    /// <summary>
    /// Priorità
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ts_priorita { get; set; } = null!;

    /// <summary>
    /// Operatore incaricato
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ts_operat { get; set; }

    /// <summary>
    /// Spese di trasporto (IVA compresa)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_spetrasp { get; set; }

    /// <summary>
    /// Spese di imballo (IVA compresa)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_speseimb { get; set; }

    /// <summary>
    /// Spese varie (IVA compresa)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_spese { get; set; }

    /// <summary>
    /// Acconto (IVA compresa)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_acconto { get; set; }

    /// <summary>
    /// Residuo da pagare (IVA compresa)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_residuo { get; set; }

    /// <summary>
    /// Codice pagamento
    /// </summary>
    public short ts_codpaga { get; set; }

    /// <summary>
    /// Note spedizione
    /// </summary>
    [Unicode(false)]
    public string? ts_note { get; set; }

    /// <summary>
    /// Data partenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ts_datapart { get; set; }

    /// <summary>
    /// Data partenza originale
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ts_datapartorig { get; set; }

    /// <summary>
    /// Spedizione assicuarata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ts_spedass { get; set; } = null!;

    /// <summary>
    /// Valore assicurato (IVA compresa)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_valass { get; set; }

    /// <summary>
    /// Note consegna
    /// </summary>
    [Unicode(false)]
    public string? ts_notecons { get; set; }

    /// <summary>
    /// Note fattura
    /// </summary>
    [Unicode(false)]
    public string? ts_notefatt { get; set; }

    /// <summary>
    /// Trasporto a cura di
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ts_traspacuradi { get; set; } = null!;

    /// <summary>
    /// Vettore
    /// </summary>
    public short ts_codvett { get; set; }

    /// <summary>
    /// ID tracking
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ts_idtracking { get; set; }

    /// <summary>
    /// Avvenuto pagamento cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ts_pagclie { get; set; } = null!;

    /// <summary>
    /// Avvenuto pagamento fornitore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ts_pagforn { get; set; } = null!;

    /// <summary>
    /// Merce pronta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ts_merpro { get; set; } = null!;

    /// <summary>
    /// Spedizione abilitata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ts_spedabil { get; set; } = null!;

    /// <summary>
    /// Data creazione 
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ts_datins { get; set; }

    /// <summary>
    /// Operatore creazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ts_opins { get; set; }

    /// <summary>
    /// Data/ora utlima modifica
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ts_ultagg { get; set; }

    /// <summary>
    /// Operatore ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ts_opnome { get; set; }
}
