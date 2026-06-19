using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Parco installato matricole
/// </summary>
[PrimaryKey("rl_codart", "rl_matric", "codditt")]
[Table("nnmatrics")]
public partial class nnmatric1
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod articolo del prodotto
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string rl_codart { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string rl_matric { get; set; } = null!;

    /// <summary>
    /// qta (def. = 1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rl_quant { get; set; }

    /// <summary>
    /// codice cliente
    /// </summary>
    public int rl_conto { get; set; }

    /// <summary>
    /// cod. indirizzo/ubicazione/installazione del prodotto
    /// </summary>
    public int rl_coddest { get; set; }

    /// <summary>
    /// data rilascio  / data installazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtrilascio { get; set; }

    /// <summary>
    /// data ultima attibvità manutenzione 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_datman1 { get; set; }

    /// <summary>
    /// data ultima attibvità manutenzione 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_datman2 { get; set; }

    /// <summary>
    /// Cod tipologia per campi speciali matricola (?)
    /// </summary>
    public short rl_codtipa { get; set; }

    /// <summary>
    /// cod. incaricato assistenza (organig)
    /// </summary>
    public int rl_incarass { get; set; }

    /// <summary>
    /// note (es. spiegazione perchè non è più in uso)
    /// </summary>
    [Unicode(false)]
    public string? rl_note { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rl_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string rl_opnome { get; set; } = null!;

    /// <summary>
    /// Matricola produttore
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rl_matrprod { get; set; }

    /// <summary>
    /// Numero contatori (tra 0 e 4)
    /// </summary>
    public short rl_numcont { get; set; }

    /// <summary>
    /// data acquisto da fornitore (per le garanzie?) &apos; fin qui rel 12
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtacqf { get; set; }

    /// <summary>
    /// status matricola Blank=in uso A=disinstallata B=persa C=In uso no serv. D=Altro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_status { get; set; } = null!;

    /// <summary>
    /// Tipo matricola P=principale A=accessorio B=...(B non usato per ora )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_tipomatr { get; set; } = null!;

    /// <summary>
    /// cod articolo princip.- di riferimento (signif. solo per i tipi A=accessori; se P è =a rl_codart)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rl_codartp { get; set; }

    /// <summary>
    /// matricola princip.- di riferimento (signif. solo per i tipi A=accessori ;  se P è =a rl_matric)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rl_matricp { get; set; }

    /// <summary>
    /// data disinstallazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtdisin { get; set; }

    /// <summary>
    /// data lettura ultima fatturazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtultfatt { get; set; }

    /// <summary>
    /// data lettura penultima fatturazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtpenultfatt { get; set; }

    /// <summary>
    /// data scadenza garanzia vendita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtscadgarven { get; set; }

    /// <summary>
    /// data scadenza garanzia acquisto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtscadgaracq { get; set; }
}
