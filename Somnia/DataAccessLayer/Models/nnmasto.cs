using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Rilasci (installazioni) NTS CRM
/// </summary>
[PrimaryKey("rl_codart", "rl_matric", "rl_datini", "codditt")]
[Table("nnmasto")]
public partial class nnmasto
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
    /// data inizio validità
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime rl_datini { get; set; }

    /// <summary>
    /// data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rl_datfin { get; set; }

    /// <summary>
    /// Tipo installazione rilascio R=rivenditore U=utente finale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_tipor { get; set; } = null!;

    /// <summary>
    /// Cod canale (es. : ut.fin/rivenditore/altro)
    /// </summary>
    public short rl_codcana { get; set; }

    /// <summary>
    /// Cod tipologia per campi speciali matricola
    /// </summary>
    public short rl_codtipa { get; set; }

    /// <summary>
    /// denominazione utente finale
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string rl_nomlic { get; set; } = null!;

    /// <summary>
    /// indirizzo
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? rl_indirlic { get; set; }

    /// <summary>
    /// città
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? rl_cittalic { get; set; }

    /// <summary>
    /// provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? rl_provlic { get; set; }

    /// <summary>
    /// cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? rl_caplic { get; set; }

    /// <summary>
    /// stato (es I , CH, ecc)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? rl_stato { get; set; }

    /// <summary>
    /// partita iva
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string rl_parivalic { get; set; } = null!;

    /// <summary>
    /// prezzo lic. listino ut. finale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rl_przlicls { get; set; }

    /// <summary>
    /// codice cliente (cod del rivenditore se tipor=R, cod del ciente diretto , se tipor=U)
    /// </summary>
    public int rl_conto { get; set; }

    /// <summary>
    /// cod. indirizzo/ubicazione/installazione del prodotto
    /// </summary>
    public int rl_coddest { get; set; }

    /// <summary>
    /// data rilascio  /data installazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtrilascio { get; set; }

    /// <summary>
    /// in assistenza
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_inass { get; set; } = null!;

    /// <summary>
    /// num. contratto ass.
    /// </summary>
    public int rl_numcontr { get; set; }

    /// <summary>
    /// commessa
    /// </summary>
    public int rl_commeca { get; set; }

    /// <summary>
    /// (solo tipor=R) Stato contratto C=in corso, S=sospeso, D=disdettato A=in corso di attivazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_status { get; set; } = null!;

    /// <summary>
    /// (Solo tipor=R) data disdetta (solo se disdettato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_datdisd { get; set; }

    /// <summary>
    /// (Solo tipor=R) data scadenza attuale del canone di assistenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_datscaass { get; set; }

    /// <summary>
    /// (Solo tipor=R) importo canone assistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rl_impoass { get; set; }

    /// <summary>
    /// (solo tipor=R) data decorrenza nel 1.o anno
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_datadec1 { get; set; }

    /// <summary>
    /// (solo tipor=R) data decorrenza attuale del canone
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_datadec { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? rl_note { get; set; }

    /// <summary>
    /// nome operatore che ha eseguito l&apos;operazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string rl_opnome { get; set; } = null!;

    /// <summary>
    /// cod. operazione variazione
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string rl_codtopc { get; set; } = null!;

    /// <summary>
    ///  Stato matricola C=attiva, P=passata ad altro riv., D=annullata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_statusm { get; set; } = null!;

    /// <summary>
    /// regione geografica
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rl_regione { get; set; }

    /// <summary>
    /// legale rappr.
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rl_legrapp { get; set; }

    /// <summary>
    /// telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? rl_telef { get; set; }

    /// <summary>
    /// fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? rl_fax { get; set; }

    /// <summary>
    /// e-mail
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? rl_email { get; set; }

    /// <summary>
    /// referente (persona)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rl_referen { get; set; }

    /// <summary>
    /// sconto canone per matricole in deroga al contratto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rl_scontocan { get; set; }

    /// <summary>
    /// sconto licenza per matricole in deroga al contratto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rl_scontolic { get; set; }

    /// <summary>
    /// sconto aggiuntivo 1 (nn ancora utilizzato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rl_sconto1 { get; set; }

    /// <summary>
    /// sconto aggiuntivo 2 (nn ancora utilizzato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rl_sconto2 { get; set; }

    /// <summary>
    /// contratto firmato 0=no 1=c.2008 2=c.2009 3=sanato 4=pregresso 5=c2002 6=c2000 7=cpre2000
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_contrfirm { get; set; } = null!;

    /// <summary>
    /// stato di rilascio della chiave : D=demo V=in attesa verifica da parte NTS C=verificata in atesa di contratto D=rialsciata def. A=scaricata def in attesa di verifica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_statuskey { get; set; } = null!;

    /// <summary>
    /// controllo chiavi multiple : N=No, P=principale, S=secondaria
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_multkey { get; set; } = null!;
}
