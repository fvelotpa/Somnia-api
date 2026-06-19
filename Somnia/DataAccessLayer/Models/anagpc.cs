using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sottoconti del PDC
/// </summary>
[PrimaryKey("pc_codpcon", "pc_conto")]
[Table("anagpc")]
[Index("pc_descr1", "pc_tipo", Name = "anagpc_i106_1")]
public partial class anagpc
{
    /// <summary>
    /// cod. p dei conti
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string pc_codpcon { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int pc_conto { get; set; }

    /// <summary>
    /// Tipo conto (sempre S)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_tipo { get; set; } = null!;

    /// <summary>
    /// Descrizione 1.a parte
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string pc_descr1 { get; set; } = null!;

    /// <summary>
    /// Descrizione (2.a parte) (non usato)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pc_descr2 { get; set; }

    /// <summary>
    /// Cod. controp. abituale (o contr. ratei/risc per i sottoc; se an_pccontropr &lt;&gt; 0 è controp abituale risconti)
    /// </summary>
    public int pc_controp { get; set; }

    /// <summary>
    /// Gest.Partite
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_partite { get; set; } = null!;

    /// <summary>
    /// Gestione Scadenziario
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_scaden { get; set; } = null!;

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? pc_opnome { get; set; }

    /// <summary>
    /// Data ora ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pc_ultagg { get; set; }

    /// <summary>
    /// Data acquisizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pc_dtaper { get; set; }

    /// <summary>
    /// Collegam. con PianoConti di  Contab. analitica ( blank=no, 1= si)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_flci { get; set; } = null!;

    /// <summary>
    /// Accettazione data/periodo compet.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_accperi { get; set; } = null!;

    /// <summary>
    /// Codice Mastro di CG
    /// </summary>
    public int pc_codmast { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? pc_note { get; set; }

    /// <summary>
    /// Note conto
    /// </summary>
    [Unicode(false)]
    public string? pc_note2 { get; set; }

    /// <summary>
    /// Rif. Piano conti Cee (1)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? pc_kpccee { get; set; }

    /// <summary>
    /// Rif. Piano conti Cee (2)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? pc_kpccee2 { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato dare
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? pc_rifricd { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato avere
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? pc_rifrica { get; set; }

    /// <summary>
    /// Conto funzionamento
    /// </summary>
    public int pc_funzion { get; set; }

    /// <summary>
    /// Tipo acquisto per quadro A dell&apos;Iva 11 (era : &apos;N&apos; non definito &apos;R&apos; =beni dest riv  &apos;S&apos;=beni strum  &apos;L&apos; =leasing A = altro )
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string pc_tipacq { get; set; } = null!;

    /// <summary>
    /// Test segno : 0=non controlla, 1=dare 2=avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_cksegno { get; set; } = null!;

    /// <summary>
    /// Imprese miste : 0=non interessa 1=altre attività 2=servizi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_conprof { get; set; } = null!;

    /// <summary>
    /// cod. totalizzatore per registro cronologico (tabella genesys)(0=non int)(15=non total. 16=cassa/banca)
    /// </summary>
    public short pc_totcron { get; set; }

    /// <summary>
    /// Controlla semplificata (0=non int. 1=non valida 2=si valida 3=valida ma non stampare sul registro iva)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_contrsemp { get; set; } = null!;

    /// <summary>
    /// Manutenzionie riparaz. (0=non int.; 1=interessa +;  2=interessa - )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_manrip { get; set; } = null!;

    /// <summary>
    /// % manut. riparazione (es. 5% oppure diversa)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pc_percman { get; set; }

    /// <summary>
    /// Colonna in stampa bilancio a sez. contrapp. (0=non interessa, 1=sez. opposta -; 2=dare; 3=avere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_colbil { get; set; } = null!;

    /// <summary>
    /// Voce Irap (0=non itenressa, else tabella genesys)
    /// </summary>
    public short pc_voceirap { get; set; }

    /// <summary>
    /// Tipo variaz. Irap (0=non interessa, 1=in aumento-; 2=in diminuz. 3=var. in aum. + valore cont. 4=variaz. in dim.+ valore contab.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_varirap { get; set; } = null!;

    /// <summary>
    /// % variaz. Irap (se 0= 100%)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pc_pervari { get; set; }

    /// <summary>
    /// calcolo costo venduto (0=non int. 1=acq. merci 1.a 2=acq.merci 2.a 3=rim.in.1.a 4=rim.in.2.a 5=ricavi 1.a 6=ricavi 2.a)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_cosvend { get; set; } = null!;

    /// <summary>
    /// % inded. Imposte dirette per i redditi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pc_indiidd { get; set; }

    /// <summary>
    /// Az. di comodo (vedi tabella genesys) 0=non int.
    /// </summary>
    public short pc_azcom { get; set; }

    /// <summary>
    /// Interessa Ricavometro imprese 1=si 0=non int.
    /// </summary>
    public short pc_ricmimp { get; set; }

    /// <summary>
    /// Interessa Ricavometro professionisti 1=si 0=non int.
    /// </summary>
    public short pc_ricmpro { get; set; }

    /// <summary>
    /// Studi settore imprese 1=si 0=non int. 2=punto/att, 3=studi e punto/att.
    /// </summary>
    public short pc_stseimp { get; set; }

    /// <summary>
    /// Studi settore professionisti 1=si 0=non int. 2=punto/att, 3=studi e punto/att.
    /// </summary>
    public short pc_stsepro { get; set; }

    /// <summary>
    /// Collegato al conto costi/ricavi sospesi (proessionisti)? : N=no S=si
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_sosppr { get; set; } = null!;

    /// <summary>
    /// Gestione Intragruppo S/N/... S=crediti/debiti/costi/ricavi intragruppo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_intragr { get; set; } = null!;

    /// <summary>
    /// % inded. IRAP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pc_indirap { get; set; }

    /// <summary>
    /// % inded. Imposte dirette per sit. economiche patrim.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pc_indiiddsit { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pc_datini { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pc_datfin { get; set; }

    /// <summary>
    /// opzioni per conto di gestione (solo se conto funz. &lt;&gt;0) (S=prendi il campo dal conto di funz.) 1=tipi di ricl. 2=irap 3=iirr 4=ricavom. 5=studi di sett 6=az. comodo 7=riclas.tabellari
    /// </summary>
    [StringLength(14)]
    [Unicode(false)]
    public string pc_opzgest { get; set; } = null!;

    /// <summary>
    /// campo libero stringa
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? pc_libstr1 { get; set; }

    /// <summary>
    /// campo libero intero
    /// </summary>
    public short pc_libint1 { get; set; }

    /// <summary>
    /// Cod. controp. abituale ratei
    /// </summary>
    public int pc_contropr { get; set; }

    [InverseProperty("anagpc")]
    public virtual ICollection<anptric> anptrics { get; set; } = new List<anptric>();

    [ForeignKey("pc_codpcon, pc_codmast")]
    [InverseProperty("anagpcs")]
    public virtual tabmast tabmast { get; set; } = null!;
}
