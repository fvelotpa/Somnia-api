using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// matricole, testata , a data (storico)
/// </summary>
[PrimaryKey("qma_matric", "qma_codsspr", "qma_tipochiave", "qma_progr", "codditt")]
[Table("nqmatrsto")]
public partial class nqmatrsto
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Prodotto (BUS) da tabsspr
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string qma_codsspr { get; set; } = null!;

    /// <summary>
    /// tipo chiave (es BX/BE/WX/WE)
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string qma_tipochiave { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string qma_matric { get; set; } = null!;

    /// <summary>
    /// progressivo foto della matricola
    /// </summary>
    [Key]
    public int qma_progr { get; set; }

    /// <summary>
    /// data e ora di generazione della foto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qma_datafoto { get; set; }

    /// <summary>
    /// Tipo foto : R=rilascio di chiave (anche downgrading) S=storicizzazione della chiame (mod. funzione batch)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qma_tipofoto { get; set; } = null!;

    /// <summary>
    /// cod articolo (forse non serve ...)-&gt; artico
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? qma_codart { get; set; }

    /// <summary>
    /// Tipo installazione rilascio R=rivenditore U=utente finale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qma_tipor { get; set; } = null!;

    /// <summary>
    /// progressivo anagrafica licenziatario
    /// </summary>
    public int qma_anaprogr { get; set; }

    /// <summary>
    /// codice cliente (cod del rivenditore se tipor=R, cod del ciente diretto , se tipor=U) (se cambia riventitore, nuova chiave !!)
    /// </summary>
    public int qma_conto { get; set; }

    /// <summary>
    /// num. contratto ass. attuale
    /// </summary>
    public int qma_numcontr { get; set; }

    /// <summary>
    /// Stato attuale contratto C=in corso, S=sospeso, D=disdettato A=in corso di attivazione N=non a contratto Z=deleted (canc logica)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qma_status { get; set; } = null!;

    /// <summary>
    /// Cod canale (es. : ut.fin/rivenditore/altro)
    /// </summary>
    public short qma_codcana { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? qma_note { get; set; }

    /// <summary>
    /// controllo chiavi multiple : N=No, P=principale, S=secondaria
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qma_multkey { get; set; } = null!;

    /// <summary>
    /// tipo chiave del prodotto della chiave primaria (è diverso solo se la matricola è di tipo secondaria)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string qma_primtipoch { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio  della chiave primaria ( è diversa solo se la matricola è di tipo secondaria)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string qma_primmatric { get; set; } = null!;

    /// <summary>
    /// stato di rilascio della chiave : D=demo V=in attesa verifica da parte NTS C=verificata in atesa di contratto D=rialsciata def. A=scaricata def in attesa di verifica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qma_statuskey { get; set; } = null!;

    /// <summary>
    /// è chiave definitiva?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qma_keydef { get; set; } = null!;

    /// <summary>
    /// è chiave demo?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qma_keydemo { get; set; } = null!;

    /// <summary>
    /// è chiave rivenditore?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qma_keyrive { get; set; } = null!;

    /// <summary>
    /// release actkey  ( es &apos;2011&apos;...) come in tabssre
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qma_codssre { get; set; } = null!;

    /// <summary>
    /// Nr. utenti su questa release
    /// </summary>
    public short qma_utenti { get; set; }

    /// <summary>
    /// Stringa opzioni
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? qma_stropzioni { get; set; }

    /// <summary>
    /// chiave di attivazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? qma_stractkey { get; set; }

    /// <summary>
    /// data rilascio  /data installazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qma_dtrilascio { get; set; }

    /// <summary>
    /// (Solo tipor=R) data ricezione disdetta (solo se qma_status=disdettato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qma_datdisdric { get; set; }

    /// <summary>
    /// (Solo tipor=R) data decorrenza disdetta (solo se qma_status=disdettato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qma_datdisd { get; set; }

    /// <summary>
    /// data scadenza chiave attivazione in quella release
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qma_datascad { get; set; }

    /// <summary>
    /// data scadenza canone &apos;NON GESTITO, NON SERVE
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qma_datscadcan { get; set; }

    /// <summary>
    /// data decorrenza canone &apos;NON GESTITO, NON SERVE
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qma_datdecan { get; set; }

    /// <summary>
    /// Contratto: 0 = NO / 1 = Contratto 2008 (default per ora) / 2 = Contratto 2009,futuro / 3 = Contratto sanato / 4 = Contratto pregresso (def per la conversione) / 5 = Contratto 2002 / 6 = Contratto 2000 / 7 = Contratto pre 2000
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? qma_contrfirm { get; set; }

    /// <summary>
    /// protetta da chiave hardware?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qma_chiavehw { get; set; } = null!;

    /// <summary>
    /// numero max di collegamenti
    /// </summary>
    public short qma_maxcolleg { get; set; }

    /// <summary>
    /// deriva da parco concorrente ? s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qma_parcconc { get; set; } = null!;

    /// <summary>
    /// revisione /id rinnovo del contratto, al momento della creazione della matricola
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qma_rev { get; set; }
}
