using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using GOLDLOAN.ModelClass;
using Microsoft.EntityFrameworkCore;
//using PSDMODULE.DataClass;

namespace PSDMODULE.PSDModel;

public partial class ModelContext : DbContext
{
    //constructor name same as class name//


    public ModelContext()
    {
    }

    public ModelContext(DbContextOptions<ModelContext> options)
        : base(options)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    }


    //dbset of whole tables//


    public virtual DbSet<PsdOtpVerification> PsdOtpVerifications { get; set; }
    public virtual DbSet<BranchMaster> BranchMasters { get; set; }
    public virtual DbSet<Customer> Customers { get; set; }
    public virtual DbSet<DistrictMaster> DistrictMasters { get; set; }
    public virtual DbSet<GeneralParameter> GeneralParameters { get; set; }

    public virtual DbSet<KeyMaster> KeyMasters { get; set; }

    public virtual DbSet<PsdChequereconcilation> PsdChequereconcilations { get; set; }

    public virtual DbSet<PrivilagedSdDepositMst> PrivilagedSdDepositMsts { get; set; }
    public virtual DbSet<Dual> Duals { get; set; } = null!;

    public virtual DbSet<PrivilagedSdDepositTran> PrivilagedSdDepositTrans { get; set; }
    public virtual DbSet<RegionMaster> RegionMasters { get; set; }

    public virtual DbSet<TransidDetail> TransidDetails { get; set; }
    public virtual DbSet<TransactionDetail> TransactionDetails { get; set; }
    public virtual DbSet<PaymentgatewayMaster> PaymentgatewayMasters { get; set; }
    public virtual DbSet<TblDepSdPsdcredit> TblDepSdPsdcredits { get; set; }
    public virtual DbSet<CustomerDetail> CustomerDetails { get; set; } = null!;
    public virtual DbSet<PsdDuplicateCheck> PsdDuplicateChecks { get; set; } = null!;
    /* protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
 #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
         => optionsBuilder.UseOracle("User Id=PSD_UAT;Password=pass#1234;Data Source=10.192.5.76:1521/macuatpdb").EnableSensitiveDataLogging();*/

    private const string SecurityKey = "ComplexKeyHere_12121";




    public string EncryptPlainTextToCipherText(string PlainText)

    {
        //EncryptPlainTextToCipherText used to encrypt the text//

        byte[] toEncryptedArray = UTF8Encoding.UTF8.GetBytes(PlainText);

        MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();

        byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));

        objMD5CryptoService.Clear();

        var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

        objTripleDESCryptoService.Key = securityKeyArray;

        objTripleDESCryptoService.Mode = CipherMode.ECB;

        objTripleDESCryptoService.Padding = PaddingMode.PKCS7;


        var objCrytpoTransform = objTripleDESCryptoService.CreateEncryptor();

        byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptedArray, 0, toEncryptedArray.Length);
        objTripleDESCryptoService.Clear();
        return Convert.ToBase64String(resultArray, 0, resultArray.Length);
    }



    public string DecryptCipherTextToPlainText(string CipherText)
    {
        //DecryptCipherTextToPlainText used to decrypt the text//

        byte[] toEncryptArray = Convert.FromBase64String(CipherText);
        MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();


        byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
        objMD5CryptoService.Clear();

        var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

        objTripleDESCryptoService.Key = securityKeyArray;

        objTripleDESCryptoService.Mode = CipherMode.ECB;

        objTripleDESCryptoService.Padding = PaddingMode.PKCS7;

        var objCrytpoTransform = objTripleDESCryptoService.CreateDecryptor();

        byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
        objTripleDESCryptoService.Clear();


        return UTF8Encoding.UTF8.GetString(resultArray);
    }



    //public static string decrypt(string ciphertext)
    //{
    //    string key = System.Configuration.ConfigurationManager.AppSettings["decryptkey"];
    //    string key = System.Configuration.ConfigurationManager.AppSettings["decryptkey"];
    //    byte[] keyBytes = Encoding.UTF8.GetBytes(key);
    //    byte[] ivBytes = new byte[16]; // IV for AES CBC mode must be 16 bytes
    //    byte[] ciphertextBytes = Convert.FromBase64String(ciphertext);

    //    using (Aes aes = Aes.Create())
    //    {
    //        aes.Key = keyBytes;
    //        aes.IV = ivBytes;
    //        aes.Mode = CipherMode.CBC;

    //        ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

    //        byte[] decryptedBytes;
    //        using (var ms = new System.IO.MemoryStream())
    //        {
    //            using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
    //            {
    //                cs.Write(ciphertextBytes, 0, ciphertextBytes.Length);
    //            }
    //            decryptedBytes = ms.ToArray();
    //        }

    //        return Encoding.UTF8.GetString(decryptedBytes);
    //    }
    //}



    //public static string EncryptAES(string plainText)
    //{
    //    string key = System.Configuration.ConfigurationManager.AppSettings["decryptkey"];
    //    Convert key to bytes
    //    byte[] keyBytes = Encoding.UTF8.GetBytes(key);
    //    byte[] iv = new byte[16];

    //    using (Aes aes = Aes.Create())
    //    {
    //        aes.Key = keyBytes;
    //        aes.IV = iv;
    //        aes.Mode = CipherMode.CBC;


    //        ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
    //        byte[] plaintextBytes = Encoding.UTF8.GetBytes(plainText);
    //        byte[] encryptedBytes;
    //        using (var ms = new System.IO.MemoryStream())
    //        {
    //            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
    //            {
    //                cs.Write(plaintextBytes, 0, plaintextBytes.Length);
    //            }
    //            encryptedBytes = ms.ToArray();
    //        }
    //        return Convert.ToBase64String(encryptedBytes);
    //    }

    //}





    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //optionsBuilder including the configuration of specific db//

        var A4 = Macom.Vault.Lib.Mvault.GetSecret("GCP_POSTGREPSD_DB_CONNECTION");
        //var decryptedText = decrypt(A4);
        var decryptedText = DecryptCipherTextToPlainText(A4);



        optionsBuilder.UseNpgsql("@\"" + decryptedText + "\"");
        optionsBuilder.UseNpgsql(decryptedText);
        optionsBuilder.EnableSensitiveDataLogging();


    }

    //date time functionality to fetch date//

    public static DateTime getDate()
     {
         //Add this code in the DBContext derived class  
         using (ModelContext db = new ModelContext())
         {
             db.Database.OpenConnection();
             using var conn = db.Database.GetDbConnection();
             var cmd = conn.CreateCommand();
             cmd.CommandText = "SELECT TO_CHAR(CURRENT_TIMESTAMP at time zone 'Asia/Calcutta', 'YYYY-MM-DD HH24:MI:SS')";
             var result = cmd.ExecuteScalar();
             db.Database.CloseConnection();
             return Convert.ToDateTime(result);
         }
     }

    //the schema and table structure defined in OnModelCreating//

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(System.Configuration.ConfigurationManager.AppSettings["psdschema"]);

        modelBuilder.HasPostgresExtension("google_columnar_engine")
            .HasPostgresExtension("google_db_advisor")
            .HasPostgresExtension("hypopg");


        //table structure of PsdDuplicateCheck//


        modelBuilder.Entity<PsdDuplicateCheck>(entity =>
        {
            entity.HasKey(e => new { e.DepositId, e.CustId, e.Type, e.DepositAmont, e.TraDt })
                .HasName("psd_duplicate_check_pkey");

            entity.ToTable("psd_duplicate_check", "maben_psd");

            entity.Property(e => e.DepositId)
                .HasMaxLength(16)
                .HasColumnName("deposit_id");

            entity.Property(e => e.CustId)
                .HasMaxLength(14)
                .HasColumnName("cust_id");

            entity.Property(e => e.Type)
                .HasMaxLength(2)
                .HasColumnName("type")
                .IsFixedLength();

            entity.Property(e => e.DepositAmont)
                .HasPrecision(12, 2)
                .HasColumnName("deposit_amont");

            entity.Property(e => e.TraDt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("tra_dt");
        });

        //table structure of PsdOtpVerification//


        modelBuilder.Entity<PsdOtpVerification>(entity =>
        {
            entity.HasKey(e => new { e.ReferenceId, e.CustomerId }).HasName("p_key");

            entity.ToTable("psd_otp_verification");

            entity.Property(e => e.ReferenceId)
                .HasPrecision(6)
                .HasColumnName("reference_id");
            entity.Property(e => e.CustomerId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("customer_id");
            entity.Property(e => e.BranchId)
                .HasPrecision(4)
                .HasColumnName("branch_id");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("customer_name");
            entity.Property(e => e.EmpCode)
                .HasPrecision(6)
                .HasColumnName("emp_code");
            entity.Property(e => e.FirmId)
                .HasPrecision(2)
                .HasColumnName("firm_id");
            entity.Property(e => e.IsOtpStatus)
                .HasPrecision(2)
                .HasColumnName("is_otp_status");
            entity.Property(e => e.ModuleId)
                .HasPrecision(2)
                .HasColumnName("module_id");
            entity.Property(e => e.Reason)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("reason");
            entity.Property(e => e.VerificationDate)
                .HasColumnType("DATE")
                .HasColumnName("verification_date");
        });

        //table structure of TblDepSdPsdcredit//



        modelBuilder.Entity<TblDepSdPsdcredit>(entity =>
        {
            entity.HasKey(e => new { e.DocId, e.SdPsdNo });

            entity.ToTable("tbl_dep_sd_psdcredit");

            entity.Property(e => e.DocId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("doc_id");
            entity.Property(e => e.SdPsdNo)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("sd_psd_no");
            entity.Property(e => e.BranchId)
                .HasPrecision(4)
                .HasColumnName("branch_id");
            entity.Property(e => e.CreditAmt)
                .HasColumnType("NUMBER(12,2)")
                .HasColumnName("credit_amt");
            entity.Property(e => e.FirmId)
                .HasPrecision(2)
                .HasColumnName("firm_id");
            entity.Property(e => e.ModuleId)
                .HasPrecision(2)
                .HasColumnName("module_id");
            entity.Property(e => e.RemovedBy)
                .HasMaxLength(25)
                //.IsUnicode(false)
                .HasColumnName("removed_by");
            entity.Property(e => e.RemovedDate)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("removed_date");
            entity.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            entity.Property(e => e.TraDt)
                .HasColumnType("DATE")
                .HasColumnName("tra_dt");
        });

        //table structure of PaymentgatewayMaster//


        modelBuilder.Entity<PaymentgatewayMaster>(entity =>
        {
            entity.HasKey(e => new { e.UserType, e.PaymentgatewayName, e.PaymentType });

            entity.ToTable("paymentgateway_master");

            entity.Property(e => e.UserType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("user_type");
            entity.Property(e => e.PaymentgatewayName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("paymentgateway_name");
            entity.Property(e => e.PaymentType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("payment_type");
            entity.Property(e => e.ComissionflatDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("comissionflat_description");
            entity.Property(e => e.CommissionFlat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("commission_flat");
            entity.Property(e => e.Functionality)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("functionality");
            entity.Property(e => e.ModuleId)
                .HasPrecision(2)
                .HasColumnName("module_id");
            entity.Property(e => e.PaymentgatewayCommission)
                .HasColumnType("NUMBER(8,6)")
                .HasColumnName("paymentgateway_commission");
            entity.Property(e => e.PaymentgatewayType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("paymentgateway_type");
            entity.Property(e => e.ProviderId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("provider_id");
        });


        //table structure of RegionMaster//


        modelBuilder.Entity<RegionMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("region_master");

            entity.Property(e => e.Afrh)
                .HasPrecision(6)
                .HasColumnName("afrh");
            entity.Property(e => e.DispId)
                .HasPrecision(2)
                .HasColumnName("disp_id");
            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("firm_id");
            entity.Property(e => e.HeadId)
                .HasPrecision(9)
                .HasColumnName("head_id");
            entity.Property(e => e.HeadName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("head_name");
            entity.Property(e => e.IaSupportHead)
                .HasPrecision(6)
                .HasColumnName("ia_support_head");
            entity.Property(e => e.IaTourHead)
                .HasPrecision(6)
                .HasColumnName("ia_tour_head");
            entity.Property(e => e.Ophead)
                .HasPrecision(7)
                .HasColumnName("ophead");
            entity.Property(e => e.Reg)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("reg");
            entity.Property(e => e.RegId)
                .HasPrecision(4)
                .HasColumnName("reg_id");
            entity.Property(e => e.RegName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("reg_name");
            entity.Property(e => e.RhHr)
                .HasPrecision(6)
                .HasColumnName("rh_hr");
            entity.Property(e => e.RhMt)
                .HasPrecision(6)
                .HasColumnName("rh_mt");
            entity.Property(e => e.RhOp)
                .HasPrecision(6)
                .HasColumnName("rh_op");
            entity.Property(e => e.StoreHead)
                .HasPrecision(6)
                .HasColumnName("store_head");
        });


        //table structure of DistrictMaster//



        modelBuilder.Entity<DistrictMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("district_master");

            entity.Property(e => e.DistrictId)
                .HasPrecision(5)
                .HasColumnName("district_id");
            entity.Property(e => e.DistrictName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("district_name");
            entity.Property(e => e.StateId)
                .HasPrecision(2)
                .HasColumnName("state_id");
        });


        //table structure of PsdChequereconcilation//


        modelBuilder.Entity<PsdChequereconcilation>(entity =>
        {
            entity.HasKey(e => new { e.FirmId, e.BranchId, e.ChequeSeq });
            //entity

            //    .ToTable("PSD_CHEQUERECONCILATION");
            entity.ToTable("psd_chequereconcilation");
            //entity
            //    .HasNoKey()
            //    .ToTable("psd_chequereconcilation");

            entity.Property(e => e.AbhId)
                .HasPrecision(6)
                .HasColumnName("abh_id");
            entity.Property(e => e.AbhVerifyDate)
                .HasColumnType("DATE")
                .HasColumnName("abh_verify_date");
            entity.Property(e => e.Amount)
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("amount");
            entity.Property(e => e.BhId)
                .HasPrecision(6)
                .HasColumnName("bh_id");
            entity.Property(e => e.BhVerifyDate)
                .HasColumnType("DATETIME")
                .HasColumnName("bh_verify_date");
            entity.Property(e => e.BranchId)
                .HasPrecision(5)
                .HasColumnName("branch_id");
            entity.Property(e => e.BranchbankId)
                .HasPrecision(5)
                .HasColumnName("branchbank_id");
            entity.Property(e => e.ChequeCleardt)
                .HasColumnType("DATE")
                .HasColumnName("cheque_cleardt");
            entity.Property(e => e.ChequeSeq)
                .HasPrecision(8)
                .HasColumnName("cheque_seq");
            entity.Property(e => e.Chequeno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("chequeno");
            entity.Property(e => e.ChqSubmiteDate)
                .HasColumnType("DATE")
                .HasColumnName("chq_submite_date");
            entity.Property(e => e.CustomerBank)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("customer_bank");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("customer_name");
            entity.Property(e => e.DepositId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("deposit_id");
            entity.Property(e => e.EmployeeCode)
                .HasPrecision(8)
                .HasColumnName("employee_code");
            entity.Property(e => e.EmployeeVerifyDate)
                .HasColumnType("DATETIME")
                .HasColumnName("employee_verify_date");
            entity.Property(e => e.FirmId)
                .HasPrecision(2)
                .HasColumnName("firm_id");
            entity.Property(e => e.ModuleId)
                .HasPrecision(2)
                .HasColumnName("module_id");
            entity.Property(e => e.RealizationDate)
                .HasColumnType("DATE")
                .HasColumnName("realization_date");
            entity.Property(e => e.RejectReason)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("reject_reason");
            entity.Property(e => e.StatusId)
                .HasPrecision(2)
                .HasColumnName("status_id");
            entity.Property(e => e.SubsidiarybankAccountno)
                .HasPrecision(16)
                .HasColumnName("subsidiarybank_accountno");
            entity.Property(e => e.SubsidiarybankName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("subsidiarybank_name");
        });

        //table structure of BranchMaster//


        modelBuilder.Entity<BranchMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("branch_master");

            entity.Property(e => e.BranchAbbr)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("branch_abbr");
            entity.Property(e => e.BranchAdd1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("branch_add1");
            entity.Property(e => e.BranchAdd2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("branch_add2");
            entity.Property(e => e.BranchAdd3)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("branch_add3");
            entity.Property(e => e.BranchAdd4)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("branch_add4");
            entity.Property(e => e.BranchAdd5)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("branch_add5");
            entity.Property(e => e.BranchAddr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("branch_addr");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("branch_code");
            entity.Property(e => e.BranchId)
                .HasPrecision(5)
                .HasColumnName("branch_id");
            entity.Property(e => e.BranchName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("branch_name");
            entity.Property(e => e.BranchNo)
                .HasPrecision(5)
                .HasColumnName("branch_no");
            entity.Property(e => e.DistrictId)
                .HasPrecision(5)
                .HasColumnName("district_id");
            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("firm_id");
            entity.Property(e => e.InaugurationDt)
                .HasColumnType("DATE")
                .HasColumnName("inauguration_dt");
            entity.Property(e => e.IntWaiverApprd)
                .HasDefaultValueSql("0")
                //.HasColumnType("NUMBER(1)")
                .HasColumnName("int_waiver_apprd");
            entity.Property(e => e.LocalBody)
                //.HasColumnType("NUMBER(1)")
                .HasColumnName("local_body");
            entity.Property(e => e.Phone1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("phone1");
            entity.Property(e => e.Phone2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("phone2");
            entity.Property(e => e.Pincode)
                .HasPrecision(7)
                .HasColumnName("pincode");
            entity.Property(e => e.RegionId)
                .HasPrecision(2)
                .HasColumnName("region_id");
            entity.Property(e => e.StateId)
                .HasPrecision(3)
                .HasColumnName("state_id");
            entity.Property(e => e.StatusId)
                .HasPrecision(2)
                .HasColumnName("status_id");
            entity.Property(e => e.TraDt)
                .HasColumnType("DATE")
                .HasColumnName("tra_dt");
            entity.Property(e => e.UptoDate)
                //.HasMaxLength(1)
                //.IsUnicode(false)
                //.IsFixedLength()
                .HasColumnName("upto_date");
        });

        //table structure of Customer//



        modelBuilder.Entity<Customer>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("customer");

            entity.Property(e => e.AltHouseName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("alt_house_name");
            entity.Property(e => e.AltLocality)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("alt_locality");
            entity.Property(e => e.AltPinSerial)
                .HasPrecision(7)
                .HasColumnName("alt_pin_serial");
            entity.Property(e => e.BranchId)
                .HasPrecision(4)
                .HasColumnName("branch_id");
            entity.Property(e => e.CardNo)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("card_no");
            entity.Property(e => e.CountryId)
                .HasPrecision(4)
                .HasColumnName("country_id");
            entity.Property(e => e.CustId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("cust_id");
            entity.Property(e => e.CustName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("cust_name");
            entity.Property(e => e.FatHus)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("fat_hus");
            entity.Property(e => e.FatHusPre)
                .HasColumnType("NUMBER")
                .HasColumnName("fat_hus_pre");
            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("firm_id");
            entity.Property(e => e.ForsFlag)
                .HasColumnType("NUMBER")
                .HasColumnName("fors_flag");
            entity.Property(e => e.HouseName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("house_name");
            entity.Property(e => e.LandMark)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("land_mark");
            entity.Property(e => e.LastModiDate)
                .HasColumnType("DATE")
                .HasColumnName("last_modi_date");
            entity.Property(e => e.Locality)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("locality");
            entity.Property(e => e.MaritalStatus)
                //.HasMaxLength(2)
                //.IsUnicode(false)
                //.IsFixedLength()
                .HasColumnName("marital_status");
            entity.Property(e => e.MothersName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("mothers_name");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.NamePre)
                // .HasColumnType("NUMBER(1)")
                .HasColumnName("name_pre");
            entity.Property(e => e.PhonModStatus)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("phon_mod_status");
            entity.Property(e => e.Phone1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHONE1");
            entity.Property(e => e.Phone2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHONE2");
            entity.Property(e => e.Phone3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PHONE3");
            entity.Property(e => e.PinSerial)
                .HasPrecision(7)
                .HasColumnName("pin_serial");
            entity.Property(e => e.PsdNo)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("psd_no");
            entity.Property(e => e.RefMobNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ref_mob_no");
            entity.Property(e => e.SancationBy)
                .HasPrecision(6)
                .HasColumnName("sancation_by");
            entity.Property(e => e.ShareNo)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("share_no");
            entity.Property(e => e.Sharecount)
                .HasPrecision(3)
                .HasColumnName("sharecount");
            entity.Property(e => e.SpouseName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("spouse_name");
            entity.Property(e => e.SpousePre)
                .HasColumnType("NUMBER")
                .HasColumnName("spouse_pre");
            entity.Property(e => e.Street)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("street");
            entity.Property(e => e.WhatsappNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("whatsapp_number");
        });


        //table structure of GeneralParameter//



        modelBuilder.Entity<GeneralParameter>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("general_parameter");

            entity.Property(e => e.AccountType)
                
                .HasColumnName("account_type");
            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("firm_id");
            entity.Property(e => e.ModuleId)
                .HasPrecision(2)
                .HasColumnName("module_id");
            entity.Property(e => e.ParmtrId)
                .HasPrecision(3)
                .HasColumnName("parmtr_id");
            entity.Property(e => e.ParmtrName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("parmtr_name");
            entity.Property(e => e.ParmtrValue)
                .HasMaxLength(42)
                .IsUnicode(false)
                .HasColumnName("parmtr_value");
            entity.Property(e => e.SubLedger)
                //.HasMaxLength(1)
                //.IsUnicode(false)
                //.IsFixedLength()
                .HasColumnName("sub_ledger");
        });

        //table structure of KeyMaster//


        modelBuilder.Entity<KeyMaster>(entity =>
        {

            entity
                .HasKey(e => new { e.FirmId, e.BranchId, e.ModuleId, e.KeyId });
            entity.ToTable("key_master");

            entity.Property(e => e.BranchId)
                .HasPrecision(4)
                .HasColumnName("branch_id");
            entity.Property(e => e.Description)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("firm_id");
            entity.Property(e => e.KeyId)
                .HasPrecision(10)
                .HasColumnName("key_id");
            entity.Property(e => e.ModuleId)
                .HasPrecision(3)
                .HasColumnName("module_id");
            entity.Property(e => e.Value)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("value");
        });

        //table structure of PrivilagedSdDepositMst//

        modelBuilder.Entity<PrivilagedSdDepositMst>(entity =>
        {
            entity.HasKey(e => e.DepositId);

            entity.ToTable("privilaged_sd_deposit_mst");

            entity.Property(e => e.DepositId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("deposit_id");
            entity.Property(e => e.Balance)
                .HasColumnType("NUMBER(15,2)")
                .HasColumnName("balance");
            entity.Property(e => e.BranchId)
                .HasPrecision(5)
                .HasColumnName("branch_id");
            entity.Property(e => e.CategoryId)
                //.HasColumnType("NUMBER(1)")
                .HasColumnName("category_id");
            entity.Property(e => e.Chqstatus)
                .HasPrecision(8)
                .HasColumnName("chqstatus");
            entity.Property(e => e.Citizen)
                //.HasMaxLength(1)
                //.IsUnicode(false)
                //.IsFixedLength()
                .HasColumnName("citizen");
            entity.Property(e => e.CloseDate)
                .HasColumnType("DATE")
                .HasColumnName("close_date");
            entity.Property(e => e.CustId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("cust_id");
            entity.Property(e => e.CustName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("cust_name");
            entity.Property(e => e.DepositAmt)
                .HasColumnType("NUMBER(12,2)")
                .HasColumnName("deposit_amt");
            entity.Property(e => e.DepositDate)
                .HasColumnType("DATE")
                .HasColumnName("deposit_date");
            entity.Property(e => e.DepositType)
                //.HasMaxLength(2)
                //.IsUnicode(false)
                //.IsFixedLength()
                .HasColumnName("deposit_type");
            entity.Property(e => e.FinInterest)
                .HasColumnType("NUMBER(15,2)")
                .HasColumnName("fin_interest");
            entity.Property(e => e.FirmId)
                .HasPrecision(2)
                .HasColumnName("firm_id");
            entity.Property(e => e.IncentiveId)
                .HasPrecision(8)
                .HasColumnName("incentive_id");
            entity.Property(e => e.IntRt)
                .HasColumnType("NUMBER(8,4)")
                .HasColumnName("int_rt");
            entity.Property(e => e.IntTfrType)
                //.HasColumnType("NUMBER(1)")
                .HasColumnName("int_tfr_type");
            entity.Property(e => e.Lien)
                //.HasMaxLength(1)
                //.IsUnicode(false)
                //.IsFixedLength()
                .HasColumnName("lien");
            entity.Property(e => e.Minor)
                .HasPrecision(8)
                .HasColumnName("minor");
            entity.Property(e => e.Mobilizer)
                .HasPrecision(14)
                .HasColumnName("mobilizer");
            entity.Property(e => e.ModuleId)
                .HasPrecision(2)
                .HasColumnName("module_id");
            entity.Property(e => e.Nominee)
                .HasPrecision(8)
                .HasColumnName("nominee");
            entity.Property(e => e.SchemeId)
                .HasPrecision(4)
                .HasColumnName("scheme_id");
            entity.Property(e => e.StatusId)
                .HasPrecision(8)
                .HasColumnName("status_id");
            entity.Property(e => e.TdsCode)
                // .HasColumnType("NUMBER(1)")
                .HasColumnName("tds_code");
            entity.Property(e => e.TransactionDate)
                .HasColumnType("DATETIME")
                .HasColumnName("transaction_date");
        });

        //table structure of Dual//

        modelBuilder.Entity<Dual>(entity =>
        {
            entity.HasKey(e => e.SysDate);
            //await _dbContext.Dual.FromSqlRaw("Select sysdate from dual;").ToListAsync();
        });

        //table structure of PrivilagedSdDepositTran//

        modelBuilder.Entity<PrivilagedSdDepositTran>(entity =>
        {
            //entity
            //    .HasNoKey();
            entity.HasKey(e => new { e.DepositId, e.TraDt, e.Type, e.Amount });
            entity.ToTable("privilaged_sd_deposit_tran");

            entity.Property(e => e.AccountNo)
                .HasPrecision(6)
                .HasColumnName("account_no");
            entity.Property(e => e.Amount)
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("amount");
            entity.Property(e => e.BranchId)
                .HasPrecision(5)
                .HasColumnName("branch_id");
            entity.Property(e => e.ContraNo)
                .HasPrecision(6)
                .HasColumnName("contra_no");
            entity.Property(e => e.DepositId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("deposit_id");
            entity.Property(e => e.Descr)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("descr");
            entity.Property(e => e.FirmId)
                .HasPrecision(2)
                .HasColumnName("firm_id");
            entity.Property(e => e.TraDt)
                .HasColumnType("DATETIME")
                .HasColumnName("tra_dt");
            entity.Property(e => e.TransId)
                .HasPrecision(7)
                .HasColumnName("trans_id");
            entity.Property(e => e.TransNo)
                .HasPrecision(7)
                .HasColumnName("trans_no");
            entity.Property(e => e.Type)
                //.HasMaxLength(1)
                //.IsUnicode(false)
                //.IsFixedLength()
                .HasColumnName("type");
            entity.Property(e => e.UserId)
                .HasPrecision(6)
                .HasColumnName("user_id");
            entity.Property(e => e.ValueDt)
                .HasColumnType("DATETIME")
                .HasColumnName("value_dt");
            entity.Property(e => e.VouchId)
                .HasPrecision(7)
                .HasColumnName("vouch_id");
        });

        //table structure of TransidDetail//


        modelBuilder.Entity<TransidDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("transid_detail");

            entity.Property(e => e.BranchId)
                .HasPrecision(4)
                .HasColumnName("branch_id");
            entity.Property(e => e.CashPay)
                .HasPrecision(8)
                .HasColumnName("cash_pay");
            entity.Property(e => e.CashPay1)
                .HasPrecision(8)
                .HasColumnName("CASH_PAY1");
            entity.Property(e => e.CashReceipt)
                .HasPrecision(8)
                .HasColumnName("cash_receipt");
            entity.Property(e => e.CashReceipt1)
                .HasPrecision(8)
                .HasColumnName("CASH_RECEIPT1");
            entity.Property(e => e.CustId)
                .HasPrecision(10)
                .HasColumnName("cust_id");
            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("firm_id");
            entity.Property(e => e.OtherCustId)
                .HasPrecision(10)
                .HasColumnName("other_cust_id");
            entity.Property(e => e.STransid)
                .HasPrecision(8)
                .HasColumnName("s_transid");
            entity.Property(e => e.SubsidaryPay)
                .HasPrecision(8)
                .HasColumnName("subsidary_pay");
            entity.Property(e => e.SubsidaryReceipt)
                .HasPrecision(8)
                .HasColumnName("subsidary_receipt");
            entity.Property(e => e.TransferPay)
                .HasPrecision(8)
                .HasColumnName("transfer_pay");
            entity.Property(e => e.TransferReceipt)
                .HasPrecision(8)
                .HasColumnName("transfer_receipt");
            entity.Property(e => e.Transno)
                .HasPrecision(8)
                .HasColumnName("transno");
            entity.Property(e => e.VouchId)
                .HasPrecision(8)
                .HasColumnName("vouch_id");
        });

        //table structure of TransactionDetail//


        modelBuilder.Entity<TransactionDetail>(entity =>
        {

            entity.HasKey(e => new { e.Type, e.TransId, e.RefId, e.Descr });
            entity.ToTable("transaction_detail");

            entity.Property(e => e.AccountNo)
                .HasPrecision(6)
                .HasColumnName("account_no");
            entity.Property(e => e.Amount)
                .HasColumnType("NUMBER(15,2)")
                .HasColumnName("amount");
            entity.Property(e => e.BranchId)
                .HasPrecision(4)
                .HasColumnName("branch_id");
            entity.Property(e => e.ContraNo)
                .HasPrecision(6)
                .HasColumnName("contra_no");
            entity.Property(e => e.Descr)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("descr");
            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("firm_id");
            entity.Property(e => e.ModuleId)
                .HasPrecision(2)
                .HasColumnName("module_id");
            entity.Property(e => e.Narration)
                .HasMaxLength(175)
                .IsUnicode(false)
                .HasColumnName("narration");
            entity.Property(e => e.PayMode)
                //.HasMaxLength(2)
                //.IsUnicode(false)
                //.IsFixedLength()
                .HasColumnName("pay_mode");
            entity.Property(e => e.RefId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ref_id");
            entity.Property(e => e.SegmentId)
                .HasPrecision(3)
                .HasDefaultValueSql("0\n")
                .HasColumnName("segment_id");
            entity.Property(e => e.TraDt)
                .HasColumnType("DATE")
                .HasColumnName("tra_dt");
            entity.Property(e => e.TransId)
                .HasPrecision(8)
                .HasColumnName("trans_id");
            entity.Property(e => e.Transno)
                .HasPrecision(8)
                .HasColumnName("transno");
            entity.Property(e => e.Type)
                //.HasMaxLength(1)
                //.IsUnicode(false)
                //.IsFixedLength()
                .HasColumnName("type");
            entity.Property(e => e.UserId)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("user_id");
            entity.Property(e => e.ValueDt)
                .HasColumnType("DATE")
                .HasColumnName("value_dt");
        });

        //table structure of CustomerDetail//


        modelBuilder.Entity<CustomerDetail>(entity =>
        {
            entity.HasKey(e => e.CustId)
                .HasName("p_customer_detail");

            entity.ToTable("customer_detail");

            entity.HasIndex(e => e.Pan, "IDX_CUSTOMER_DETAIL");

            entity.HasIndex(e => e.RegDate, "IX_CUSTOMER_DETAIL");

            entity.Property(e => e.CustId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("cust_id");

            entity.Property(e => e.Age)
                .HasPrecision(3)
                .HasColumnName("age");

            entity.Property(e => e.Caste)
                .HasPrecision(2)
                .HasColumnName("caste");

            entity.Property(e => e.CerExpDate)
                .HasColumnType("DATE")
                .HasColumnName("cer_exp_date");

            entity.Property(e => e.Citizen)
                .HasPrecision(2)
                .HasColumnName("citizen");

            entity.Property(e => e.CountryId)
                .HasPrecision(2)
                .HasColumnName("country_id");

            entity.Property(e => e.CustType)
                .HasPrecision(2)
                .HasColumnName("cust_type");

            entity.Property(e => e.DateOfBirth)
                .HasColumnType("DATE")
                .HasColumnName("date_of_birth");

            entity.Property(e => e.EmailId)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("email_id");

            entity.Property(e => e.EmpCode)
                .HasPrecision(6)
                .HasColumnName("emp_code");

            entity.Property(e => e.Gender)
                .HasPrecision(2)
                .HasColumnName("gender");

            entity.Property(e => e.GlEnhance)
                .HasPrecision(2)
                .HasColumnName("gl_enhance");

            entity.Property(e => e.GstType)
                .HasPrecision(1)
                .HasColumnName("gst_type");

            entity.Property(e => e.Gstin)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("gstin");

            entity.Property(e => e.GuardianName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("guardian_name");

            entity.Property(e => e.LandCerNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("land_cer_no");

            entity.Property(e => e.LandCertId)
                .HasPrecision(3)
                .HasColumnName("land_cert_id");

            entity.Property(e => e.LandDtls)
                .HasPrecision(2)
                .HasColumnName("land_dtls");

            entity.Property(e => e.MaritalStatus)
                .HasPrecision(2)
                .HasColumnName("marital_status");

            entity.Property(e => e.NumFchild)
                .HasPrecision(2)
                .HasColumnName("num_fchild");

            entity.Property(e => e.NumMchild)
                .HasPrecision(2)
                .HasColumnName("num_mchild");

            entity.Property(e => e.OccupationId)
                .HasPrecision(2)
                .HasColumnName("occupation_id");

            entity.Property(e => e.OfficialEmailId)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("official_email_id");

            entity.Property(e => e.Pan)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("pan");

            entity.Property(e => e.PassportNo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("passport_no");

            entity.Property(e => e.PhotoPath)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("photo_path");

            entity.Property(e => e.Purposeofloan)
                .HasPrecision(2)
                .HasColumnName("purposeofloan");

            entity.Property(e => e.RegDate)
                .HasColumnType("DATE")
                .HasColumnName("reg_date");

            entity.Property(e => e.Religion)
                .HasPrecision(2)
                .HasColumnName("religion");

            entity.Property(e => e.XplusStatus)
                .HasPrecision(1)
                .HasColumnName("xplus_status")
                .HasDefaultValueSql("0");
        });



        OnModelCreatingPartial(modelBuilder);
    }
    //modelcreationpartial of model builder//

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
