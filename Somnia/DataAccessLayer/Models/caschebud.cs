using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Schema Budget CA, righe dettaglio
/// </summary>
[PrimaryKey("pb_codgrua", "pb_tipork", "pb_coddica", "pb_codtcdc", "pb_escompg", "pb_rev", "pb_riga")]
[Table("caschebud")]
[Index("pb_riga", Name = "caschebud_keyec")]
[Index("pb_coddica", Name = "caschebud_pbt_coddica")]
public partial class caschebud
{
    /// <summary>
    /// cod gruppo aziende
    /// </summary>
    [Key]
    public short pb_codgrua { get; set; }

    /// <summary>
    /// Tipo Budget
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string pb_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. aggregazione budget (tabdica)
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string pb_coddica { get; set; } = null!;

    /// <summary>
    /// tipologia di centro di costo (come in testata) a cui lo schema si apllica
    /// </summary>
    [Key]
    public short pb_codtcdc { get; set; }

    /// <summary>
    /// Esercizio gruppo
    /// </summary>
    [Key]
    public short pb_escompg { get; set; }

    /// <summary>
    /// n. revisione (0=base)
    /// </summary>
    [Key]
    public short pb_rev { get; set; }

    /// <summary>
    /// Riga (anche ins. tra una riga e l&apos;altra...)
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pb_riga { get; set; }

    /// <summary>
    /// cod sezione gruppo all&apos;interno del budget
    /// </summary>
    public short pb_codscbg { get; set; }

    /// <summary>
    /// ordinamento righe in visulizzazione
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string pb_ordin { get; set; } = null!;

    /// <summary>
    /// cod. voce budget (-&gt; tabvoca)
    /// </summary>
    [StringLength(9)]
    [Unicode(false)]
    public string pb_codvoca { get; set; } = null!;

    /// <summary>
    /// formula (vedremo)(per le voci calcolate)
    /// </summary>
    [Unicode(false)]
    public string? pb_formula { get; set; }

    /// <summary>
    /// tipo voce a budget (dati a preventivo) : I=inputato dall&apos;utente R=ribaltato,  da centri/altro   T=Totale progr   ;V=Sola Visualizzazione   ; F=Calcolata da formula; S=totale di sezione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_tipovoc { get; set; } = null!;

    /// <summary>
    /// tipo di dato visualizzato : V=valore Q=qta E=entrambi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_tipodatov { get; set; } = null!;

    /// <summary>
    /// cod. driver per raggrupp.per ribaltam.  in uscita (per ragruppare  i costi della riga ad altre righe) (driverSorg)
    /// </summary>
    [StringLength(9)]
    [Unicode(false)]
    public string pb_coddriv { get; set; } = null!;

    /// <summary>
    /// tipo di valorizzazione della riga (dati a consuntivo) (I=importato da registrazioni; R=ribaltato; F= calcolato dalla formula; B=copia lo stesso dato presente a budget T=totale progressivo S=totale di sezione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_tipoconsu { get; set; } = null!;

    /// <summary>
    /// gest qta a budget (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_gestqtab { get; set; } = null!;

    /// <summary>
    /// unità misura (se necessario)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? pb_unmis { get; set; }

    /// <summary>
    /// Dare/Avere (D=costo, A=ricavo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_darave { get; set; } = null!;

    /// <summary>
    /// riga cancellata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_deleted { get; set; } = null!;
}
