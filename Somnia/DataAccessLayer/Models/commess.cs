using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Commesse C.A.
/// </summary>
[PrimaryKey("co_comme", "codditt")]
[Table("commess")]
public partial class commess
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Commessa
    /// </summary>
    [Key]
    public int co_comme { get; set; }

    /// <summary>
    /// Cod. Cliente
    /// </summary>
    public int co_conto { get; set; }

    /// <summary>
    /// Descrizione Commessa (1)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? co_descr1 { get; set; }

    /// <summary>
    /// Descrizione Commessa (2)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? co_descr2 { get; set; }

    /// <summary>
    /// Data apertura commessa
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_dtaper { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_dtagg { get; set; }

    /// <summary>
    /// Data Chiusura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_dtchiu { get; set; }

    /// <summary>
    /// Data massima
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_dtscad { get; set; }

    /// <summary>
    /// Note (altre note)
    /// </summary>
    [Unicode(false)]
    public string? co_note { get; set; }

    /// <summary>
    /// Listino per addebito materiali (non usato)
    /// </summary>
    public short co_listmat { get; set; }

    /// <summary>
    /// Importo Totale Ricavi previsto (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal co_impricavi { get; set; }

    /// <summary>
    /// Importo Totale Provvigioni Previsto  (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal co_impprov { get; set; }

    /// <summary>
    /// Importo provvigioni Inputate  (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal co_impprovimp { get; set; }

    /// <summary>
    /// Importo Ricavi Inputati  (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal co_impricaviimp { get; set; }

    /// <summary>
    /// Percentuale avanzamento lavori  (non usato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal co_percavlav { get; set; }

    /// <summary>
    /// Cod. Settore/area
    /// </summary>
    public int co_codseta { get; set; }

    /// <summary>
    /// Cod. area
    /// </summary>
    public short co_codarea { get; set; }

    /// <summary>
    /// Tipo documento (ic) origine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string co_tipork { get; set; } = null!;

    /// <summary>
    /// Anno doc orig
    /// </summary>
    public short co_anno { get; set; }

    /// <summary>
    /// Serie numerazione documento orig
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string co_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento orig
    /// </summary>
    public int co_numord { get; set; }

    /// <summary>
    /// Riga doc. orig
    /// </summary>
    public int co_riga { get; set; }

    /// <summary>
    /// cod. progetto
    /// </summary>
    public int co_codprog { get; set; }

    /// <summary>
    /// stato commessa (1=emettere offerta 2=emessa offerta 3=respinta 4=aperta 5 =chiusa) ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string co_stato { get; set; } = null!;

    /// <summary>
    /// tipo commessa (?)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string co_codtcom { get; set; } = null!;

    /// <summary>
    /// data e ora dell&apos;ultimo salvataggio della commessa
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_ultagg { get; set; }

    /// <summary>
    /// nome ultimo utente che ha salvato la commessa
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? co_opnome { get; set; }

    /// <summary>
    /// tipo impianto
    /// </summary>
    public short co_codtimp { get; set; }

    /// <summary>
    /// Cod. destinazione (=sito)
    /// </summary>
    public int co_coddest { get; set; }

    /// <summary>
    /// sede/divisione aziendale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string co_sede { get; set; } = null!;

    /// <summary>
    /// nome sottocartella dove va inserito i documenti
    /// </summary>
    [StringLength(255)]
    public string? co_cartella { get; set; }

    /// <summary>
    /// identificativo del contratto quadro applicato nella preventivazione
    /// </summary>
    public int co_cqprogr { get; set; }

    /// <summary>
    /// Cod. risorsa responsabile commessa
    /// </summary>
    public int co_respons { get; set; }

    /// <summary>
    /// Cod. intermediario (da anagra)
    /// </summary>
    public int co_coninterm { get; set; }

    /// <summary>
    /// Cod. Gestore (da anagra)
    /// </summary>
    public int co_congestore { get; set; }

    /// <summary>
    /// data ult. agg da proeseb
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_dataggb { get; set; }

    /// <summary>
    /// data ult. agg comchiu
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_dataggc { get; set; }

    /// <summary>
    /// Aperta in modifica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string co_apmod { get; set; } = null!;

    /// <summary>
    /// Nome utente che l&apos;ha aperta in modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? co_opnomeap { get; set; }

    /// <summary>
    /// Note tecniche
    /// </summary>
    [Unicode(false)]
    public string? co_notetecn { get; set; }

    /// <summary>
    /// Note gestionali
    /// </summary>
    [Unicode(false)]
    public string? co_notegest { get; set; }

    /// <summary>
    /// Note commerciali
    /// </summary>
    [Unicode(false)]
    public string? co_notecomm { get; set; }

    /// <summary>
    /// priorità (non usato) &apos;&apos;&apos;----  fin qui 15
    /// </summary>
    public short co_prior { get; set; }

    /// <summary>
    /// cod. centro produttivo associato alla commessa
    /// </summary>
    public short co_codcena { get; set; }

    /// <summary>
    /// Cod. dimensione ca
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string co_coddica { get; set; } = null!;

    /// <summary>
    /// valore dimensione
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string co_coddicv { get; set; } = null!;

    /// <summary>
    /// Cod. tipologia centro di costo /comm (per l&apos;applic. degli schemi)
    /// </summary>
    public short co_codtcdc { get; set; }

    /// <summary>
    /// Commessa chiusa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string co_chiusa { get; set; } = null!;

    [InverseProperty("commess")]
    public virtual ICollection<comop> comops { get; set; } = new List<comop>();

    [InverseProperty("commess")]
    public virtual ICollection<prevent> prevents { get; set; } = new List<prevent>();

    [InverseProperty("commess")]
    public virtual ICollection<subcomm> subcomms { get; set; } = new List<subcomm>();

    [InverseProperty("commess")]
    public virtual ICollection<task> tasks { get; set; } = new List<task>();
}
