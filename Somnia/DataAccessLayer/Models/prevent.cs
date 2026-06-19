using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testate preventivi (gest.progetti)
/// </summary>
[PrimaryKey("pre_commeca", "pre_prevnum", "pre_prevrev", "pre_varid", "codditt")]
[Table("prevent")]
public partial class prevent
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Num commessa
    /// </summary>
    [Key]
    public int pre_commeca { get; set; }

    /// <summary>
    /// Num preventivo
    /// </summary>
    [Key]
    public int pre_prevnum { get; set; }

    /// <summary>
    /// Num revisione preventivo
    /// </summary>
    [Key]
    public short pre_prevrev { get; set; }

    /// <summary>
    /// id. variante
    /// </summary>
    [Key]
    public short pre_varid { get; set; }

    /// <summary>
    /// Descr del preventivo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string pre_descr { get; set; } = null!;

    /// <summary>
    /// Note preventivo
    /// </summary>
    [Unicode(false)]
    public string? pre_note { get; set; }

    /// <summary>
    /// Descrizione per l&apos;offerta
    /// </summary>
    [Unicode(false)]
    public string? pre_desoff { get; set; }

    /// <summary>
    /// Status del preventivo (1=incorso 2=emesso 3=approv 4=resp 5=annullato 6=conf.con riserva)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pre_stato { get; set; } = null!;

    /// <summary>
    /// Trattamento del preventivo ai fini costi (a caricodi C=cliente A=azienda)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pre_tratt { get; set; } = null!;

    /// <summary>
    /// Tipo preventivazione : interna o esterna (esterna=soli prezzi, non operativo per la consuntivaz.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pre_intest { get; set; } = null!;

    /// <summary>
    /// Prezzo richiesto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_przrich { get; set; }

    /// <summary>
    /// prezzo concordato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_przconc { get; set; }

    /// <summary>
    /// Costo totale preventivato (somma di basecost)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_costotot { get; set; }

    /// <summary>
    /// Perc. Ricarico/margine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pre_ricar { get; set; }

    /// <summary>
    /// nome operatore che ha emesso il prev.
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? pre_opnomeo { get; set; }

    /// <summary>
    /// nome operatore che ha emesso/mod il prev.
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? pre_opnome { get; set; }

    /// <summary>
    /// data inserimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datins { get; set; }

    /// <summary>
    /// data ultimo aggiornamento prev
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_ultagg { get; set; }

    /// <summary>
    /// Listino (generico) applicabile per la preventivazione (prezzi)
    /// </summary>
    public short pre_listino { get; set; }

    /// <summary>
    /// Listino (generico) applicabile per la preventivazione (costi)
    /// </summary>
    public short pre_listinoc { get; set; }

    /// <summary>
    /// Tipo commessa (es. tipo impianto) (?) da cui parte il preventivo
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string pre_codtcom { get; set; } = null!;

    /// <summary>
    /// Data inizio preventivazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datinipr { get; set; }

    /// <summary>
    /// Datafine preventivazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datifipr { get; set; }

    /// <summary>
    /// Data approvazione interna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datappr { get; set; }

    /// <summary>
    /// Data emissione (=invio) prev. al cliente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datempr { get; set; }

    /// <summary>
    /// Dataric. esito dal cliente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datrices { get; set; }

    /// <summary>
    /// Data annullamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datannul { get; set; }

    /// <summary>
    /// Cod. caus. esito preventivo (per statistiche)
    /// </summary>
    public short pre_codespr { get; set; }

    /// <summary>
    /// Data richiesta di offerta da parte del cliente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datrdocl { get; set; }

    /// <summary>
    /// Data scad. offerta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datscof { get; set; }

    /// <summary>
    /// Data proroga present. offerta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datpror { get; set; }

    /// <summary>
    /// Data ricezione richiesta di offerta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pre_datricrdo { get; set; }

    /// <summary>
    /// id. del contratto quadro appllicato
    /// </summary>
    public int? pre_cqprogr { get; set; }

    /// <summary>
    /// Prezzo totale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_prztot { get; set; }

    /// <summary>
    /// somma dei costi effettivi (effettivi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_actcost { get; set; }

    /// <summary>
    /// somma dei costi a finire (effettivi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_remcost { get; set; }

    /// <summary>
    /// somma delle diff di costo (effettivi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_diffcost { get; set; }

    /// <summary>
    /// costi programmati totali alla data (ordini ed effettivi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_totcost { get; set; }

    /// <summary>
    /// somma delle diff di costo totale (ordini e effettivi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_totdiffcost { get; set; }

    /// <summary>
    /// Descrizione piano fatturazione (per l&apos;offerta)
    /// </summary>
    [Unicode(false)]
    public string? pre_despfat { get; set; }

    /// <summary>
    /// Descrizione piano di pagamento (per l&apos;offerta)
    /// </summary>
    [Unicode(false)]
    public string? pre_desppag { get; set; }

    /// <summary>
    /// Descrizione piano di consegne (per l&apos;offerta)
    /// </summary>
    [Unicode(false)]
    public string? pre_despcon { get; set; }

    /// <summary>
    /// Riferimento (doc. del cliente)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pre_riferim { get; set; }

    /// <summary>
    /// costi effettivi totali  (ordini ed effettivi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_totactcost { get; set; }

    /// <summary>
    /// costi rimanenti  totali a (ordini ed effettivi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_totremcost { get; set; }

    /// <summary>
    /// costi programmati  (su effettivi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_cost { get; set; }

    /// <summary>
    /// importo fatturato a titolo definitivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_actfattdef { get; set; }

    /// <summary>
    /// importo fatturato a titolo di acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_actfattacc { get; set; }

    /// <summary>
    /// importo fatturato riman a titolo definitivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_remfattdef { get; set; }

    /// <summary>
    /// importo fatturato riman a titolo di acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_remfattacc { get; set; }

    /// <summary>
    /// importo fatturato differenza a titolo definitivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_difffattdef { get; set; }

    /// <summary>
    /// importo fatturato differenza a titolo di acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_difffattacc { get; set; }

    /// <summary>
    /// importo previsto costi indiretti (di cui..)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_basecostind { get; set; }

    /// <summary>
    /// importo  costi indiretti inputati (di cui..)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_actcostind { get; set; }

    /// <summary>
    /// importo previsto fatture definit.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_basefattdef { get; set; }

    /// <summary>
    /// importo previsto fatture acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_basefattacc { get; set; }

    /// <summary>
    /// importo  costi indiretti programmati (di cui..)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pre_costind { get; set; }

    /// <summary>
    /// priorità (non usato)
    /// </summary>
    public short pre_prior { get; set; }

    [InverseProperty("prevent")]
    public virtual ICollection<comchiu> comchius { get; set; } = new List<comchiu>();

    [ForeignKey("pre_commeca, codditt")]
    [InverseProperty("prevents")]
    public virtual commess commess { get; set; } = null!;

    [InverseProperty("prevent")]
    public virtual ICollection<task> tasks { get; set; } = new List<task>();
}
