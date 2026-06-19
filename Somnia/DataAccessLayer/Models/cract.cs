using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Leads (aziende/sogg. potenziali)
/// </summary>
[PrimaryKey("ca_codcrac", "codditt")]
[Table("cract")]
public partial class cract
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) attività
    /// </summary>
    [Key]
    public int ca_codcrac { get; set; }

    /// <summary>
    /// Codice lead
    /// </summary>
    public int ca_codlead { get; set; }

    /// <summary>
    /// Codice opportunità (se presente)
    /// </summary>
    public int ca_codoppo { get; set; }

    /// <summary>
    /// descr. attività (sintetica)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ca_oggetto { get; set; } = null!;

    /// <summary>
    /// cod. tipo att. /contatto (da qui poi si deduce se e-mail, appuntam., telef. ecc. con specifica tipologia) (tabtaco)
    /// </summary>
    public short ca_codtaco { get; set; }

    /// <summary>
    ///         ( ex: cod. stato attività (dipende dal campo sopra) (tabsatc))
    /// </summary>
    public short ca_codsatc { get; set; }

    /// <summary>
    /// Stato : D=da eseguire ,  E=eseguito/chiuso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_status { get; set; } = null!;

    public int ca_opinc { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ca_note { get; set; }

    /// <summary>
    /// modifica Stato opportunità (quando chiuso) : modifica in  blank =nulla A=aperto, da trattare S=sospeso per em. offerta O=sospeso in attesa risposta su offerta C=chiuso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_modoppo { get; set; } = null!;

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ca_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ca_opnome { get; set; }

    /// <summary>
    /// data eseguito (OBSOLETO)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ca_dataes { get; set; }

    /// <summary>
    /// ora eseguito (OBSOLETO)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_oraes { get; set; }

    /// <summary>
    /// tempo eseguito (OBSOLETO)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_tempes { get; set; }

    /// <summary>
    /// campo libero stringa
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ca_libstr1 { get; set; }

    /// <summary>
    /// campo libero intero
    /// </summary>
    public short ca_libint1 { get; set; }

    /// <summary>
    /// data prev esecuzione (per appunt.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ca_dataprev { get; set; }

    /// <summary>
    /// ora prev. esecuzione (per app.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_oraprev { get; set; }

    public int ca_opincpr { get; set; }

    /// <summary>
    /// luogo attività
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ca_luogo { get; set; }

    /// <summary>
    /// altre persone coinvolte
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ca_altrep { get; set; }

    public int ca_opincpr2 { get; set; }

    public int ca_opincpr3 { get; set; }

    public int ca_opincpr4 { get; set; }

    /// <summary>
    /// persona del lead con cui debbo parlare/ho parlato
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ca_persona { get; set; }

    /// <summary>
    /// Server : Data/ora ultimo agg. (GMT)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ca_servdtua { get; set; }

    /// <summary>
    /// Server : cancellato s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_servdeleted { get; set; } = null!;

    /// <summary>
    /// client remoto : cod. cract provvisorio (per gli inseriti non ancora aggiornati sul server.)
    /// </summary>
    public int ca_clircodcprov { get; set; }

    /// <summary>
    /// client remoto : cancellato s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_clirdeleted { get; set; } = null!;

    /// <summary>
    /// client remoto : aggiornato s/n (se ciè stato inserito, modificato, cancellato dall&apos;ultima sincronia)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_clirupdated { get; set; } = null!;

    /// <summary>
    /// client remoto : Data/ora ultimo agg. (GMT)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ca_clirdtua { get; set; }

    public int ca_opinc2 { get; set; }

    public int ca_opinc3 { get; set; }

    public int ca_opinc4 { get; set; }

    /// <summary>
    /// tempo previsto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_temppr { get; set; }

    /// <summary>
    /// Nome operatore proprietario &apos; new crm : rel 15
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ca_opnomeinc { get; set; } = null!;

    /// <summary>
    /// Tipo e (sempre !)  (per collegamento uno  a molti tra testoff e cract) NEW
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_tdtipork { get; set; } = null!;

    /// <summary>
    /// Anno offerta
    /// </summary>
    public short ca_tdanno { get; set; }

    /// <summary>
    /// Serie offerta
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ca_tdserie { get; set; } = null!;

    /// <summary>
    /// Numero offerta
    /// </summary>
    public int ca_tdnumord { get; set; }

    /// <summary>
    /// n. versione
    /// </summary>
    public int ca_tdvers { get; set; }

    /// <summary>
    /// Mail meeting inviata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_maimeetinv { get; set; } = null!;

    /// <summary>
    /// Cod. campagna
    /// </summary>
    public short ca_codcamp { get; set; }

    /// <summary>
    /// Progressivo Organizzazione di riferimento
    /// </summary>
    public int ca_organig { get; set; }

    /// <summary>
    /// Indica se emettere il promemoria dell&apos;attività (&apos;S&apos;,&apos;N&apos;)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_promem { get; set; } = null!;

    /// <summary>
    /// Indica il numero di minuti prima della data/ora prevista per emettere il promemoria
    /// </summary>
    public int ca_promin { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int ca_codleaddest { get; set; }

    /// <summary>
    /// Codice obiettivo
    /// </summary>
    public int ca_codobi { get; set; }

    /// <summary>
    /// Codice Girovisite
    /// </summary>
    public int ca_gi_code { get; set; }

    /// <summary>
    /// cod (id) attività ricorrente
    /// </summary>
    public int ca_codcracric { get; set; }

    /// <summary>
    /// Codice chiamata CS
    /// </summary>
    public int ca_codchia { get; set; }

    /// <summary>
    /// Codice attività CS
    /// </summary>
    public int ca_codattp { get; set; }

    /// <summary>
    /// Interlocutore attività
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ca_interlocutore { get; set; } = null!;
}
