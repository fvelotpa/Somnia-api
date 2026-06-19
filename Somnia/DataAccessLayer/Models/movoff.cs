using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe Offerte (CRM)
/// </summary>
[PrimaryKey("mo_numord", "mo_tipork", "mo_anno", "mo_serie", "mo_vers", "codditt", "mo_riga")]
[Table("movoff")]
[Index("mo_codart", Name = "movoff_key11")]
public partial class movoff
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mo_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mo_anno { get; set; }

    /// <summary>
    /// Serie numerazione documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mo_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mo_numord { get; set; }

    /// <summary>
    /// n. versione
    /// </summary>
    [Key]
    public int mo_vers { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    public int mo_riga { get; set; }

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mo_codart { get; set; } = null!;

    /// <summary>
    /// Data Consegna (non obbl.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_datcons { get; set; }

    /// <summary>
    /// consegna : giorni dalla conferma
    /// </summary>
    public short mo_consggconf { get; set; }

    /// <summary>
    /// unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_unmis { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mo_descr { get; set; }

    /// <summary>
    /// Colli ordinati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_colli { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant { get; set; }

    /// <summary>
    /// Evasione C/S C=no S=si (S=trasformato in riga IC)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevas { get; set; } = null!;

    /// <summary>
    /// Prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezzo { get; set; }

    /// <summary>
    /// Sconto 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont1 { get; set; }

    /// <summary>
    /// Sconto 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont2 { get; set; }

    /// <summary>
    /// Sconto 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont3 { get; set; }

    /// <summary>
    /// Cod. Iva
    /// </summary>
    public short mo_codiva { get; set; }

    /// <summary>
    /// Prezzo Iva compresa
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_preziva { get; set; }

    /// <summary>
    /// prezzo in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezvalc { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? mo_note { get; set; }

    /// <summary>
    /// Stampa/omaggi/sc merce
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_stasino { get; set; } = null!;

    /// <summary>
    /// Prezzo di listino
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prelist { get; set; }

    /// <summary>
    /// Cod. linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string mo_codcfam { get; set; } = null!;

    /// <summary>
    /// Valore  della riga ordine (qta * prz / perqta - sconti )
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valore { get; set; }

    /// <summary>
    /// Descizione aggiuntiva
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mo_desint { get; set; }

    /// <summary>
    /// Unità misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_ump { get; set; } = null!;

    /// <summary>
    /// Confermato dal cliente S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_confermato { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_rilasciato { get; set; } = null!;

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura3 { get; set; }

    /// <summary>
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_ultagg { get; set; }

    /// <summary>
    /// Per qta prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_perqta { get; set; }

    /// <summary>
    /// Flag kit (nessuno, anal. sintet, comp.anal, comp.sint)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flkit { get; set; } = null!;

    /// <summary>
    /// Rif. alla riga del padre-kit
    /// </summary>
    public int mo_ktriga { get; set; }

    /// <summary>
    /// Prezzo con iva in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezivav { get; set; }

    /// <summary>
    /// Valore residuo riga in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valorev { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont6 { get; set; }

    /// <summary>
    /// Flag prz netto (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprznet { get; set; } = null!;

    /// <summary>
    /// Flag riga a forfait (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flforf { get; set; } = null!;

    /// <summary>
    /// Un. Mis. prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_umprz { get; set; } = null!;

    /// <summary>
    /// fase : --- sotto aggiunti
    /// </summary>
    public short mo_fase { get; set; }

    /// <summary>
    /// cod. fornitore
    /// </summary>
    public int mo_codforn { get; set; }

    /// <summary>
    /// Prezzo di costo (acquisto)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_costo { get; set; }

    /// <summary>
    /// perc. ricarico
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_perrica { get; set; }

    /// <summary>
    /// percorso file da stampare (word)
    /// </summary>
    [StringLength(255)]
    public string? mo_pathfile { get; set; }

    /// <summary>
    /// Cod. promozione
    /// </summary>
    public short mo_codtpro { get; set; }

    /// <summary>
    /// abbandonato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_abband { get; set; } = null!;

    /// <summary>
    /// Data Conferma cliente (non obbl.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_datconf { get; set; }

    /// <summary>
    /// cod. causale rifiuto (non gestito per ora) --- fin qui rel 11
    /// </summary>
    public short mo_codmsos { get; set; }

    /// <summary>
    /// collegam. alla riga di attprevc
    /// </summary>
    public int mo_codattp { get; set; }

    /// <summary>
    /// collegam. alla riga di nnricambi
    /// </summary>
    public int mo_codrica { get; set; }

    /// <summary>
    /// Riga di attprevcd
    /// </summary>
    public short mo_apriga { get; set; }

    /// <summary>
    /// Sconto di promozione in %
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scontp { get; set; }

    /// <summary>
    /// Sconto a valore forfettario (non unitario) in valuta 0 (non utilizzato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scontv { get; set; }

    /// <summary>
    /// Codice 1° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mo_codrepr1 { get; set; }

    /// <summary>
    /// Codice 2° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mo_codrepr2 { get; set; }

    /// <summary>
    /// Codice 3° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mo_codrepr3 { get; set; }

    /// <summary>
    /// Codice 4° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mo_codrepr4 { get; set; }

    /// <summary>
    /// Codice 5° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mo_codrepr5 { get; set; }

    /// <summary>
    /// Codice 6° promozione alla quale ha partecipato la riga
    /// </summary>
    public int mo_codrepr6 { get; set; }

    /// <summary>
    /// Codice 1° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr1out { get; set; }

    /// <summary>
    /// Codice 2° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr2out { get; set; }

    /// <summary>
    /// Codice 3° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr3out { get; set; }

    /// <summary>
    /// Codice 4° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr4out { get; set; }

    /// <summary>
    /// Codice 5° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr5out { get; set; }

    /// <summary>
    /// Codice 6° promozione applicata sulla riga
    /// </summary>
    public int mo_codrepr6out { get; set; }

    /// <summary>
    /// Tipo Riga Documento (&apos;N&apos; = Normale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_tiporiga { get; set; } = null!;

    /// <summary>
    /// Prezzo modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprzmod { get; set; } = null!;

    /// <summary>
    /// Sconto 1 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc1mod { get; set; } = null!;

    /// <summary>
    /// Sconto 2 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc2mod { get; set; } = null!;

    /// <summary>
    /// Sconto 3 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc3mod { get; set; } = null!;

    /// <summary>
    /// Sconto 4 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc4mod { get; set; } = null!;

    /// <summary>
    /// Sconto 5 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc5mod { get; set; } = null!;

    /// <summary>
    /// Sconto 6 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flsc6mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 1 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov1mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 2 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov2mod { get; set; } = null!;

    /// <summary>
    /// Valore totale sconti a percentuale differiti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_scpercdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov1percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov2percdiff { get; set; }

    /// <summary>
    /// Provvigione 3 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov3mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 4 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov4mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 5 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprov5mod { get; set; } = null!;

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov3percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov4percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_prov5percdiff { get; set; }

    /// <summary>
    /// Codice Agente 1
    /// </summary>
    public short mo_codagen { get; set; }

    /// <summary>
    /// Codice Agente 2
    /// </summary>
    public short mo_codagen2 { get; set; }

    /// <summary>
    /// Codice Agente 3
    /// </summary>
    public short mo_codagen3 { get; set; }

    /// <summary>
    /// Codice Agente 4
    /// </summary>
    public short mo_codagen4 { get; set; }

    /// <summary>
    /// Codice Agente 5
    /// </summary>
    public short mo_codagen5 { get; set; }

    /// <summary>
    /// costo medio/ultimo/standard al momento dell&apos;ins. riga
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_costorel { get; set; }

    /// <summary>
    /// Data calcolo costi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_costoreldt { get; set; }

    /// <summary>
    /// Codice attribuito da cliente o fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_codarfo { get; set; }

    /// <summary>
    /// Descrizione calcolo prezzo
    /// </summary>
    [StringLength(2000)]
    [Unicode(false)]
    public string? mo_descalcprz { get; set; }

    /// <summary>
    /// Descrizione calcolo sconto
    /// </summary>
    [StringLength(2000)]
    [Unicode(false)]
    public string? mo_descalcscn { get; set; }

    /// <summary>
    /// Descrizione calcolo provvigione
    /// </summary>
    [StringLength(2000)]
    [Unicode(false)]
    public string? mo_descalcprv { get; set; }

    [ForeignKey("mo_numord, mo_anno, mo_serie, mo_tipork, mo_vers, codditt")]
    [InverseProperty("movoffs")]
    public virtual testoff testoff { get; set; } = null!;
}
