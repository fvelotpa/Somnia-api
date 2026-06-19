using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella tipi attività/contatto (CRM)
/// </summary>
[PrimaryKey("tb_codtaco", "codditt")]
[Table("tabtaco")]
[Index("codditt", "tb_codtaco", "tb_agenda", Name = "IX_tabtaco_key1")]
public partial class tabtaco
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo attività/contatto (max 99)
    /// </summary>
    [Key]
    public short tb_codtaco { get; set; }

    /// <summary>
    /// Descrizione tipo att./contatto
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_destaco { get; set; } = null!;

    /// <summary>
    /// Tipologia : A=appuntam.T=telef.F=Fax E=email  P= invio posta O=emiss. offerta G=generico/altro N=Note C=Cambio Org.S=Cambio Status Com.U=Opport.Aperta Q=Qualifica L=Squalifica I=Intervento Tecnico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipolc { get; set; } = null!;

    /// <summary>
    /// default invio fax
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_defF { get; set; } = null!;

    /// <summary>
    /// default invio e-mail
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_defE { get; set; } = null!;

    /// <summary>
    /// default emiss. offerta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_defO { get; set; } = null!;

    /// <summary>
    /// colore (per agenda) (defualt = bianco)
    /// </summary>
    public int tb_color { get; set; }

    /// <summary>
    /// solo consuntivo &apos;N&apos; (cioè già chiuso), prev. e consuntivo S (prima si apre poi si chiude)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_prevcons { get; set; } = null!;

    /// <summary>
    /// modifica Stato opportunità (quando chiuso) : modifica in  blank =nulla A=aperto, da trattare S=sospeso per em. offerta O=sospeso in attesa risposta su offerta C=chiuso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modoppo { get; set; } = null!;

    /// <summary>
    /// priorità (1=normale, 0.5 bassa, 2 = alta ecc.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_prior { get; set; }

    /// <summary>
    /// Tempo reminder (in minuti) (per Outlook)
    /// </summary>
    public int tb_temporem { get; set; }

    /// <summary>
    /// default creazione nota
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_defN { get; set; } = null!;

    /// <summary>
    /// default opportunità aperta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_defU { get; set; } = null!;

    /// <summary>
    /// default cambio organizzazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_defC { get; set; } = null!;

    /// <summary>
    /// default cambio status commerciale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_defS { get; set; } = null!;

    /// <summary>
    /// Mostra in agenda
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_agenda { get; set; } = null!;

    /// <summary>
    /// Mostra nella griglia attività
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gridattiv { get; set; } = null!;

    /// <summary>
    /// Status proposto per fatturazione (&apos; &apos; = come da tipo chiamata, S= da fatturare, N= non fatturare, I= in attesa di informazioni, A= da analizzare)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_statusfatt { get; set; } = null!;

    /// <summary>
    /// default qualifica obiettivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_defQ { get; set; } = null!;

    /// <summary>
    /// default squalifica obiettivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_defL { get; set; } = null!;
}
