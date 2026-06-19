using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tt_coddimd", "instid")]
[Table("TTDIMD")]
public partial class TTDIMD
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// n. progr. di campo (cioè della dim
    /// </summary>
    [Key]
    public short tt_coddimd { get; set; }

    /// <summary>
    /// Descrizione del campo (della dimensione)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tt_desdimd { get; set; }

    /// <summary>
    /// scenario (fisso 1 per ora)
    /// </summary>
    public short tt_scenario { get; set; }

    /// <summary>
    /// gruppo nella selezione delle dimensioni (1=cliente/fornitore, 2=prodotto 3= periodo 4=documento , per ora)
    /// </summary>
    public short tt_gruppo { get; set; }

    /// <summary>
    /// flag se presente il combo codice/descr/cod+descr/descr+cod nella selezione del campo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_flcombo { get; set; } = null!;

    /// <summary>
    /// nome tabella.campo da prelevare nella query dinamica (cod. o campo unico)
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tt_fieldname { get; set; }

    /// <summary>
    /// nome tabella.campo da prelevare nella query dinamica (descriizone)
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tt_fieldnamd { get; set; }

    /// <summary>
    /// riga selezionata nella griglia S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_selez { get; set; } = null!;

    /// <summary>
    /// valore del compo per le righe selezionate con scelta tra cod/descr ecc : blank=nulla C=solo codice D=descrizione E=cod+descr F=descr+cod
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_valcombo { get; set; } = null!;

    /// <summary>
    /// alias per query e int. colonne (#potrebbe essere modificato se rel. a estensioni anagrafiche#)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tt_alias { get; set; }

    /// <summary>
    /// numero ordine click riga in grigia (per ordine campi select)
    /// </summary>
    public int tt_order { get; set; }

    /// <summary>
    /// Tipo campo S=stringa N=nuemro D=data Q=quantità (non  usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipo { get; set; } = null!;

    /// <summary>
    /// ordine nella griglia dei dettagli (non gestito per ora)
    /// </summary>
    public short tt_orderdet { get; set; }

    /// <summary>
    /// Visulaizza nelle dimensioni (per ora non gest)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_visdim { get; set; } = null!;

    /// <summary>
    /// Visulaizza nelkla griglia dettaglio (per ora non gest.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_visdet { get; set; } = null!;

    /// <summary>
    /// alias per query e int. colonne# Quello originale di tabdimd#
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tt_aliasorig { get; set; }
}
