using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testate Offerte (CRM)
/// </summary>
[PrimaryKey("td_numord", "td_anno", "td_serie", "td_tipork", "td_vers", "codditt")]
[Table("testoff")]
public partial class testoff
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice lead
    /// </summary>
    public int td_codlead { get; set; }

    /// <summary>
    /// Tipo e (sempre !)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string td_tipork { get; set; } = null!;

    /// <summary>
    /// Anno offerta
    /// </summary>
    [Key]
    public short td_anno { get; set; }

    /// <summary>
    /// Serie offerta
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string td_serie { get; set; } = null!;

    /// <summary>
    /// Numero offerta
    /// </summary>
    [Key]
    public int td_numord { get; set; }

    /// <summary>
    /// n. versione
    /// </summary>
    [Key]
    public int td_vers { get; set; }

    /// <summary>
    /// Cod. opportunità
    /// </summary>
    public int td_codoppo { get; set; }

    /// <summary>
    /// Data offerta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime td_datord { get; set; }

    /// <summary>
    /// Riferimento del richiedente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? td_riferim { get; set; }

    /// <summary>
    /// Alla cortese attenzione di ...
    /// </summary>
    [Unicode(false)]
    public string? td_ca { get; set; }

    /// <summary>
    /// Oggetto
    /// </summary>
    [Unicode(false)]
    public string? td_oggetto { get; set; }

    public int td_opinc { get; set; }

    /// <summary>
    /// Cod. Tipo bolla/fattura (&apos;tipo oeprazione&apos;)
    /// </summary>
    public short td_tipobf { get; set; }

    /// <summary>
    /// Data consegna merce (non obbl)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datcons { get; set; }

    /// <summary>
    /// consegna : giorni dalla conferma
    /// </summary>
    public short td_consggconf { get; set; }

    /// <summary>
    /// descr. estesa consegna (es. per conferma entro il...)
    /// </summary>
    [Unicode(false)]
    public string? td_desconsx { get; set; }

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short td_codpaga { get; set; }

    /// <summary>
    /// descr. estesa modalità pagamento
    /// </summary>
    [Unicode(false)]
    public string? td_despagax { get; set; }

    /// <summary>
    /// Validità offerta (gg)
    /// </summary>
    public short td_validgg { get; set; }

    /// <summary>
    /// Modalità fatturazione
    /// </summary>
    [Unicode(false)]
    public string? td_modfatt { get; set; }

    /// <summary>
    /// Mod. di resa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? td_modresa { get; set; }

    /// <summary>
    /// Mod. di spedizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? td_modsped { get; set; }

    /// <summary>
    /// Mod. di installazione
    /// </summary>
    [Unicode(false)]
    public string? td_modinst { get; set; }

    /// <summary>
    /// Mod.altro 1
    /// </summary>
    [Unicode(false)]
    public string? td_modalt1 { get; set; }

    /// <summary>
    /// Mod.altro 2
    /// </summary>
    [Unicode(false)]
    public string? td_modalt2 { get; set; }

    /// <summary>
    /// Codice Agente
    /// </summary>
    public short td_codagen { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short td_listino { get; set; }

    /// <summary>
    /// 1° sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_scont1 { get; set; }

    /// <summary>
    /// 2° sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_scont2 { get; set; }

    /// <summary>
    /// Sconto pagamento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_scopag { get; set; }

    /// <summary>
    /// Importo Bolli
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_bolli { get; set; }

    /// <summary>
    /// Imposto Spese Incasso
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speinc { get; set; }

    /// <summary>
    /// Importo Spese Trasporto/Accessorie
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speacc { get; set; }

    /// <summary>
    /// Importo Spese Trasporto/Accessorie in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speaccv { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short td_valuta { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_cambio { get; set; }

    /// <summary>
    /// Scorporo (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_scorpo { get; set; } = null!;

    /// <summary>
    /// Note ordine
    /// </summary>
    [Unicode(false)]
    public string? td_note { get; set; }

    /// <summary>
    /// Ordine evaso (cioè trasf. in IC)  N=no  S=trasformato in IC , anche in parte
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_flevas { get; set; } = null!;

    /// <summary>
    /// Ordine inviato/stampato (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_flstam { get; set; } = null!;

    /// <summary>
    /// Confermato (da cliente , ma non ancora emesso IC)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_confermato { get; set; } = null!;

    /// <summary>
    /// Rilasciato (= approvato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_rilasciato { get; set; } = null!;

    /// <summary>
    /// operatore che ha Chiuso il prev. (operat) (automatico)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? td_opevas { get; set; }

    /// <summary>
    /// data chiusura (automatico)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datevas { get; set; }

    /// <summary>
    /// data conferma da parte del cliente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datconf { get; set; }

    /// <summary>
    /// operatore che ha rilasciato il prev. (operat)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? td_oprila { get; set; }

    /// <summary>
    /// data rilascio/autorizzazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datrila { get; set; }

    /// <summary>
    /// Cod. Porto
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? td_porto { get; set; }

    /// <summary>
    /// Cod. conto (solo se lead di stato attivo) (da lead)
    /// </summary>
    public int td_conto { get; set; }

    /// <summary>
    /// Codice 1° destinazione (da lead)
    /// </summary>
    public int td_coddest { get; set; }

    /// <summary>
    /// Codice 2° destinazione
    /// </summary>
    public int td_coddest2 { get; set; }

    /// <summary>
    /// Cod. esenzione Iva
    /// </summary>
    public short td_codese { get; set; }

    /// <summary>
    /// Cod. 2.o Agente
    /// </summary>
    public short td_codagen2 { get; set; }

    /// <summary>
    /// Addebita spese incasso (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_flspinc { get; set; } = null!;

    /// <summary>
    /// Addebita spese bolli (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_flboll { get; set; } = null!;

    /// <summary>
    /// Importo abbuono
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_abbuono { get; set; }

    /// <summary>
    /// Totale omaggi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totomag { get; set; }

    /// <summary>
    /// Totale ordine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totdoc { get; set; }

    /// <summary>
    /// Totale ordine in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totdocv { get; set; }

    /// <summary>
    /// Totale merce netto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? td_totmerce { get; set; }

    /// <summary>
    /// Totale merce netto in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totmercev { get; set; }

    /// <summary>
    /// Totale merce lordo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totlordo { get; set; }

    /// <summary>
    /// Totale merce lordo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totlordov { get; set; }

    /// <summary>
    /// Cod. Abi banca cliente
    /// </summary>
    public int td_abi { get; set; }

    /// <summary>
    /// Cod. Cab banca cliente
    /// </summary>
    public int td_cab { get; set; }

    /// <summary>
    /// Descr. banca
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? td_banc1 { get; set; }

    /// <summary>
    /// Descr. filiale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? td_banc2 { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime td_ultagg { get; set; }

    /// <summary>
    /// Bolli valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_bolliv { get; set; }

    /// <summary>
    /// Spese acc. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speincv { get; set; }

    /// <summary>
    /// Abbuono. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_abbuonov { get; set; }

    /// <summary>
    /// Tot. omaggi in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totomagv { get; set; }

    /// <summary>
    /// Campi cambiati/forzati dall&apos;utente
    /// </summary>
    public int td_ccambiati { get; set; }

    /// <summary>
    /// Spese Imballo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speimb { get; set; }

    /// <summary>
    /// Spese Imballo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speimbv { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string td_opnome { get; set; } = null!;

    /// <summary>
    /// cod. linea (solo TCO)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string td_codcfam { get; set; } = null!;

    /// <summary>
    /// Percorso file 1 (doc)
    /// </summary>
    [StringLength(255)]
    public string? td_pathfile1 { get; set; }

    /// <summary>
    /// Percorso file 2 (doc)
    /// </summary>
    [StringLength(255)]
    public string? td_pathfile2 { get; set; }

    /// <summary>
    /// Percorso file finale  (doc)
    /// </summary>
    [StringLength(255)]
    public string? td_pathfilefin { get; set; }

    /// <summary>
    /// cod (id) attività
    /// </summary>
    public int td_codcrac { get; set; }

    /// <summary>
    /// Abbandonato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_abband { get; set; } = null!;

    /// <summary>
    /// Annullato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_annull { get; set; } = null!;

    /// <summary>
    /// Chiuso S/N --- fin qui rel 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_chiuso { get; set; } = null!;

    /// <summary>
    /// Cod. chiamata
    /// </summary>
    public int td_codchia { get; set; }

    /// <summary>
    /// Sul client disconnesso : da trasferire S/N Si = inserito sul client e non ancora trasferito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_clidatrasf { get; set; } = null!;

    /// <summary>
    /// cod (id) attività prevista di commessa
    /// </summary>
    public int td_codattp { get; set; }

    /// <summary>
    /// Cod. conto fatturazione
    /// </summary>
    public int td_contfatt { get; set; }

    /// <summary>
    /// Nome operatore &apos; new crm : rel 15
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string td_opnomeinc { get; set; } = null!;

    /// <summary>
    /// Cod. campagna
    /// </summary>
    public short td_codcamp { get; set; }

    /// <summary>
    /// Referente dell&apos;offerta
    /// </summary>
    public int td_organig { get; set; }

    /// <summary>
    /// 1.o codice Iva (il castelletto iva è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    public short td_codiva_1 { get; set; }

    /// <summary>
    /// 2.o codice Iva
    /// </summary>
    public short td_codiva_2 { get; set; }

    /// <summary>
    /// 3.o codice Iva
    /// </summary>
    public short td_codiva_3 { get; set; }

    /// <summary>
    /// 4.o codice Iva
    /// </summary>
    public short td_codiva_4 { get; set; }

    /// <summary>
    /// 5.o codice Iva
    /// </summary>
    public short td_codiva_5 { get; set; }

    /// <summary>
    /// 6.o codice Iva
    /// </summary>
    public short td_codiva_6 { get; set; }

    /// <summary>
    /// 7.o codice Iva
    /// </summary>
    public short td_codiva_7 { get; set; }

    /// <summary>
    /// 8.o codice Iva
    /// </summary>
    public short td_codiva_8 { get; set; }

    /// <summary>
    /// 1.o Imponibile  (il castelletto iva è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_1 { get; set; }

    /// <summary>
    /// 2.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_2 { get; set; }

    /// <summary>
    /// 3.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_3 { get; set; }

    /// <summary>
    /// 4.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_4 { get; set; }

    /// <summary>
    /// 5.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_5 { get; set; }

    /// <summary>
    /// 6.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_6 { get; set; }

    /// <summary>
    /// 7.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_7 { get; set; }

    /// <summary>
    /// 8.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_8 { get; set; }

    /// <summary>
    /// 1.o Imposta  (il castelletto iva è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_1 { get; set; }

    /// <summary>
    /// 2.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_2 { get; set; }

    /// <summary>
    /// 3.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_3 { get; set; }

    /// <summary>
    /// 4.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_4 { get; set; }

    /// <summary>
    /// 5.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_5 { get; set; }

    /// <summary>
    /// 6.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_6 { get; set; }

    /// <summary>
    /// 7.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_7 { get; set; }

    /// <summary>
    /// 8.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_8 { get; set; }

    /// <summary>
    /// 1.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_1 { get; set; }

    /// <summary>
    /// 2.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_2 { get; set; }

    /// <summary>
    /// 3.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_3 { get; set; }

    /// <summary>
    /// 4.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_4 { get; set; }

    /// <summary>
    /// 5.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_5 { get; set; }

    /// <summary>
    /// 6.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_6 { get; set; }

    /// <summary>
    /// 7.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_7 { get; set; }

    /// <summary>
    /// 8.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_8 { get; set; }

    /// <summary>
    /// 1.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_1 { get; set; }

    /// <summary>
    /// 2.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_2 { get; set; }

    /// <summary>
    /// 3.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_3 { get; set; }

    /// <summary>
    /// 4.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_4 { get; set; }

    /// <summary>
    /// 5.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_5 { get; set; }

    /// <summary>
    /// 6.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_6 { get; set; }

    /// <summary>
    /// 7.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_7 { get; set; }

    /// <summary>
    /// 8.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_8 { get; set; }

    /// <summary>
    /// Data scad. 1.a rata  (il castelletto scadenze è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_1 { get; set; }

    /// <summary>
    /// Data scad. 2.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_2 { get; set; }

    /// <summary>
    /// Data scad. 3.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_3 { get; set; }

    /// <summary>
    /// Data scad. 4.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_4 { get; set; }

    /// <summary>
    /// Data scad. 5.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_5 { get; set; }

    /// <summary>
    /// Data scad. 3.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_6 { get; set; }

    /// <summary>
    /// Data scad. 4.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_7 { get; set; }

    /// <summary>
    /// Data scad. 5.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_8 { get; set; }

    /// <summary>
    /// Importo 1. rata (il castelletto scadenze è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_1 { get; set; }

    /// <summary>
    /// Importo 2. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_2 { get; set; }

    /// <summary>
    /// Importo 3. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_3 { get; set; }

    /// <summary>
    /// Importo 4. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_4 { get; set; }

    /// <summary>
    /// Importo 5. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_5 { get; set; }

    /// <summary>
    /// Importo 3. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_6 { get; set; }

    /// <summary>
    /// Importo 4. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_7 { get; set; }

    /// <summary>
    /// Importo 5. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_8 { get; set; }

    /// <summary>
    /// Tipo pag. rata 1 (il castelletto scadenze è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    public short td_tippaga_1 { get; set; }

    /// <summary>
    /// Tipo pag. rata 2
    /// </summary>
    public short td_tippaga_2 { get; set; }

    /// <summary>
    /// Tipo pag. rata 3
    /// </summary>
    public short td_tippaga_3 { get; set; }

    /// <summary>
    /// Tipo pag. rata 4
    /// </summary>
    public short td_tippaga_4 { get; set; }

    /// <summary>
    /// Tipo pag. rata 5
    /// </summary>
    public short td_tippaga_5 { get; set; }

    /// <summary>
    /// Tipo pag. rata 3
    /// </summary>
    public short td_tippaga_6 { get; set; }

    /// <summary>
    /// Tipo pag. rata 4
    /// </summary>
    public short td_tippaga_7 { get; set; }

    /// <summary>
    /// Tipo pag. rata 5
    /// </summary>
    public short td_tippaga_8 { get; set; }

    /// <summary>
    /// Importo 1. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_1 { get; set; }

    /// <summary>
    /// Importo 2. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_2 { get; set; }

    /// <summary>
    /// Importo 3. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_3 { get; set; }

    /// <summary>
    /// Importo 4. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_4 { get; set; }

    /// <summary>
    /// Importo 5. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_5 { get; set; }

    /// <summary>
    /// Importo 3. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_6 { get; set; }

    /// <summary>
    /// Importo 4. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_7 { get; set; }

    /// <summary>
    /// Importo 5. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_8 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 1
    /// </summary>
    public int td_codtes { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 2
    /// </summary>
    public int td_codtes2 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 3
    /// </summary>
    public int td_codtes3 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 4
    /// </summary>
    public int td_codtes4 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 5
    /// </summary>
    public int td_codtes5 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 6
    /// </summary>
    public int td_codtes6 { get; set; }

    /// <summary>
    /// Data validità promozione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datpromo { get; set; }

    /// <summary>
    /// Ora validità promozione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_orpromo { get; set; }

    /// <summary>
    /// ECommerce: numero offerta da app. esterna 
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? td_numordweb { get; set; }

    /// <summary>
    /// ECommerce: versione offerta da app. esterna 
    /// </summary>
    public int td_versweb { get; set; }

    /// <summary>
    /// note compilate in automatico da TABNOTECF per avvisi a cli/for (siamo chiusi per ferie da, ...)
    /// </summary>
    [Unicode(false)]
    public string? td_notecf { get; set; }

    /// <summary>
    /// Cod. 3.o Agente
    /// </summary>
    public short td_codagen3 { get; set; }

    /// <summary>
    /// Cod. 4.o Agente
    /// </summary>
    public short td_codagen4 { get; set; }

    /// <summary>
    /// Cod. 5.o Agente
    /// </summary>
    public short td_codagen5 { get; set; }

    /// <summary>
    /// Codice Iva Spese Incasso
    /// </summary>
    public short td_codivaspeinc { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotaor)
    /// </summary>
    [Unicode(false)]
    public string? td_testonota { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotacons)
    /// </summary>
    [Unicode(false)]
    public string? td_testonotacons { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotafat)
    /// </summary>
    [Unicode(false)]
    public string? td_testonotafat { get; set; }

    /// <summary>
    /// Cod. 6.o Agente
    /// </summary>
    public short td_codagen6 { get; set; }

    /// <summary>
    /// Cod. 7.o Agente
    /// </summary>
    public short td_codagen7 { get; set; }

    /// <summary>
    /// Cod. 8.o Agente
    /// </summary>
    public short td_codagen8 { get; set; }

    /// <summary>
    /// Cod. 9.o Agente
    /// </summary>
    public short td_codagen9 { get; set; }

    /// <summary>
    /// Cod. 10.o Agente
    /// </summary>
    public short td_codagen10 { get; set; }

    /// <summary>
    /// Sconto pagamento finanziario (nei documenti viene considerato solo nel totale documento come abbuono)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_scopagaf { get; set; }

    /// <summary>
    /// Data crezione ordine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datcreaz { get; set; }

    /// <summary>
    /// Ora creazione dell&apos;ordine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_orcreaz { get; set; }

    /// <summary>
    /// Operatore che ha creato l&apos;ordine
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? td_opcreaz { get; set; }

    /// <summary>
    /// Stampa prezzi
    /// </summary>
    public int td_przstp { get; set; }

    /// <summary>
    /// Tipo stampa prezzi
    /// </summary>
    public int td_tipoprzstp { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int td_codleaddest { get; set; }

    /// <summary>
    /// anno collezione (anche zero) (TCO)
    /// </summary>
    public short td_annotco { get; set; }

    /// <summary>
    /// cod. stagione (TCO)
    /// </summary>
    public short td_codstag { get; set; }

    /// <summary>
    /// Modello documento
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? td_modellidoc { get; set; }

    /// <summary>
    /// Percentuale di acconto (Drop Shipping)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_percacc { get; set; }

    /// <summary>
    /// Acconto versato (Drop Shipping)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal td_accvers { get; set; }

    [InverseProperty("testoff")]
    public virtual ICollection<movoff> movoffs { get; set; } = new List<movoff>();
}
